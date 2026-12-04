"""Summarize synthetic QTE comparisons, including every holdout failure.

Usage: python tools/analyze-qte-results.py TestResults/qte-closed-loop-final.json
No access to a game, screenshots or the personal database.
"""
import collections
import argparse
import json
import pathlib

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument("report", type=pathlib.Path)
parser.add_argument("--after-seed", type=int, default=120)
args = parser.parse_args()
source = args.report
data = json.loads(source.read_text(encoding="utf-8"))
cases = {s["Name"]: s for s in data["Scenarios"]}
rows = [r for r in data["Results"] if r["Seed"] > args.after_seed]
if not rows:
    raise SystemExit("No trials in the requested seed range.")
groups = collections.defaultdict(list)
for row in rows:
    groups[(row["Logic"], row["Cadence"])].append(row)
summary = []
for (logic, cadence), trials in groups.items():
    duration = sum(r["DurationMs"] for r in trials)
    summary.append(dict(
        Logic=logic, Cadence=cadence, Trials=len(trials), Wins=sum(r["Win"] for r in trials),
        Outcomes=dict(collections.Counter(r["End"] for r in trials)),
        MeanTrialZoneFraction=sum(r["InZone"] for r in trials)/len(trials),
        DurationWeightedZoneFraction=sum(r["InZone"]*r["DurationMs"] for r in trials)/duration,
        ExitsPerMinute=60000*sum(r["Exits"] for r in trials)/duration,
        RecoveriesPerMinute=60000*sum(r["Recoveries"] for r in trials)/duration,
        MaxExcursionMs=max(r["MaxExcursionMs"] for r in trials),
        CommandStartsPerMinute=60000*sum(r["Changes"] for r in trials)/duration,
        ReversalsPerMinute=60000*sum(r["Reversals"] for r in trials)/duration,
    ))
failures = []
for row in rows:
    if row["Win"]:
        continue
    case = cases[row["Scenario"]]
    final = row["FailureTail"][-1]
    sign = {"Left": -1, "Right": 1, None: 0}[final["Held"]]
    error = .5-row["FinalPosition"]
    next_step = row["FinalDrift"]+sign*case["Authority"]
    # These are observed facts from this model, not claims about recoverability
    # in the actual game or an attribution of a fish's rarity/difficulty.
    facts = [row["End"]]
    if row["LostFrames"]:
        facts.append("injected missing images occurred")
    if row["MaxAgeMs"] > 35:
        facts.append("delivery age exceeded one 35ms physics tick")
    if abs(row["FinalDrift"]) > case["Authority"]:
        facts.append("final drift magnitude exceeded the direct input step")
    if abs(error) > case["Green"]/2:
        facts.append("outside target at end")
        facts.append("final net step towards centre" if next_step*error > 0 else "final net step away from centre")
    if row["End"] == "timeout":
        facts.append("synthetic 30s limit, not a real-game escape")
    failures.append(dict(Scenario=row["Scenario"], Seed=row["Seed"], Logic=row["Logic"], Cadence=row["Cadence"],
                         Facts=facts, FinalProgress=final["Progress"], MaxExcursionMs=row["MaxExcursionMs"],
                         Last24PhysicsSteps=row["FailureTail"]))
target = source.with_name(source.stem+"-analysis.json")
target.write_text(json.dumps(dict(SyntheticOnly=True,Summary=summary,Failures=failures), indent=2), encoding="utf-8")
print(json.dumps(summary, indent=2))
print(f"Analyzed {len(failures)} holdout failures across four comparison arms: {target}")
