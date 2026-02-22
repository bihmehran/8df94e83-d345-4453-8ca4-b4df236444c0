# Longest Increasing Subsequence

Given a string of space-separated integers, find the longest run of numbers where each value is strictly greater than the one before it. If two runs tie for length, the one that appears first wins.

For example: `6 1 5 9 2` → `1 5 9`


## How it works

Walk through the numbers once, left to right. You're keeping track of the current streak where it started and how long it's been going. The moment a number is smaller than or equal to the one before it, the streak is broken, so you start counting again from that point.
Once you reach the end, you've got your answer. Ties take care of themselves: you only swap out your saved best when something comes along that's actually longer, so whatever streak hits the top length first just naturally stays there.

## Project layout

```
.
├── src/LIS.Core/        ← the actual solution lives here
├── tests/LIS.Tests/     ← xUnit tests
├── .github/workflows/   ← CI config
├── .editorconfig        ← formatting rules
└── Dockerfile
```
## Running it

You'll need the [.NET 8 SDK]


**With Docker**

`docker build` restores and compiles. `docker run` is what actually executes the tests — this is a library so there's nothing else to run.

```bash
docker build -t lis-test .
docker run --rm lis-test
```