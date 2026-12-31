#!/usr/bin/env bash

# ==============================================================================
# Lesson 14: For Loops
# Purpose: Repeat commands over a known list of items or a fixed numeric range.
# Two forms in Bash:
#   1. 'for-in' (POSIX portable) — C# mental model: foreach (var item in list)
#   2. C-style 'for (( ... ))' (Bash extension) — C# mental model: for (int i = 0; ...)
#
# Gotcha: Avoid 'for i in $(ls /dir)' in real scripts—filenames with spaces get
# split into broken items. Use a glob pattern (/etc/*) instead.
# ==============================================================================

# 1. Looping over a list of numbers
for integer in 1 2 3 4 5 6 7
do
    echo "$integer"
done

echo ""

# 2. Looping over words (whitespace-separated list)
for word in some string statement
do
    echo "$word"
done

echo ""

# 3. Looping over command output / directory entries
# Instructor demo: $(ls /etc/) — splits on whitespace (avoid for real scripts)
# Safer alternative: for i in /etc/*
for i in /etc/*
do
    echo "$i"
done

echo ""

# 4. C-style for loop (Bash extension; no '$' needed on variables inside (( )))
for ((i=0; i<=10; i++))
do
    echo "$i"
done