# Review round 1 — general

Written by the host from review/round-1/verdict.json.

- Scope reviewed: 713626d466b3eff2fb4fdb654cb25bd2bfe1f910..4b4b39f850937c69ef5fb9c03f9a30adb690d144
- Round: 1
- Axis: general
- Reviewer: reviewer-claude (claude-opus-5-6)
- Answer: Blocked

## Findings


### M1 — Severity: suggestion — Status: open

- Location: AGENTS.md:4

Opportunity. The Yoga revision link is frozen and nothing says to replace it. It points at commit fd83877 of task 181's to-do checklist, which is a plan to record the revision, not the recorded value. The task constraint says task 181 adds the pointer and that this file should link to the recorded value. Trigger (produced): task 181 lands and records the value beside the converter, then the steps of backlog task 195 move it forward. Task 181's checklist does not mention AGENTS.md, so nothing prompts anyone to update this link. Impact: the porting rule, the most important line in the file, keeps sending agents to the old revision d0396793b301 without any warning. Fix: keep the interim link, and add one short sentence to AGENTS.md saying that task 181 must replace it with a link to the recorded value beside the converter. Alternatively, drop the link and let task 181 add the pointer, as the constraint says. Do not copy the hash into AGENTS.md. Recurrence: once task 181 lands, a relative link to the single recorded file on the current branch cannot go stale.

## Reviewer notes

Reviewed AGENTS.md, CLAUDE.md, the deleted agents.md and the kitchen record against the task, the implementer restatement, recommendation T3 and RR-consumer-02 in task 174, and documentation/developer/standards/testing.md.

Restatement: it matches the task, so there is no misread to record. M1 concerns how one constraint was carried out, not how it was restated.

Stale content: the dead Yoga path, the dotnet build and test commands, the link to the deleted csharp-coding.md, and the FlexValue and LayoutResult names are all gone. No tracked file outside the kanban records still refers to agents.md.

Commands: build, test and verify-samples all appear in `./bin/dev --capabilities`. The filter examples name a real class and method, and the implementer recorded all three passing.

Fixie conventions: checked by decompiling TimeWarp.Fixie 3.1.0 with ilspycmd, a targeted read to confirm the documented attribute behavior. Public methods on public classes are discovered. NotTest applies to classes. Skip takes a reason. Input is repeatable. TestTag applies to classes and methods. Setup and Cleanup run around each case.

Revision link: the target exists on origin/master at the pinned commit, but it is a frozen to-do checklist that will go stale (M1).

Related work: the size keyword exception belongs to task 187, and deleting the old testing document belongs to task 192, so neither is missing here. No audit baseline entry counts agents.md. The recorded validation is enough for a docs-only change.
