#!/usr/bin/env bash

# ==============================================================================
# Lesson 21: Loop Control — break
# Purpose: Exit a loop immediately and resume execution after 'done'.
# C# mental model: identical to 'break;' inside a for/while/foreach loop.
#
# SYNTAX:
#   break       - Exits ONLY the current (innermost) loop. Same as 'break 1'.
#   break 2     - Exits 2 enclosing loops (inner + outer). C# does not support
#                 this directly without a flag or goto.
# ==============================================================================

# 1. Stop reading input immediately when "stop" is entered
while true
do
    read -rp "enter a number (or 'stop'): " num

    if [[ "${num,,}" == "stop" ]]; then
        echo "Exiting loop..."
        break
    fi

    echo "You entered: $num"
done

echo ""

# 2. Nested loop with plain 'break' — exits ONLY the inner loop (j)
echo "--- Plain 'break' (inner loop only) ---"
for i in 1 2 3
do
    for j in 1 2 3
    do
        if [[ $i -eq 2 && $j -eq 2 ]]; then
            echo "Breaking INNER loop at i=$i, j=$j"
            break
        fi
        echo "i=$i, j=$j"
    done
done

echo ""

# 3. Nested loop with 'break 2' — exits BOTH inner (j) and outer (i) loops
echo "--- 'break 2' (both loops) ---"
for i in 1 2 3
do
    for j in 1 2 3
    do
        if [[ $i -eq 2 && $j -eq 2 ]]; then
            echo "Breaking BOTH loops at i=$i, j=$j"
            break 2
        fi
        echo "i=$i, j=$j"
    done
done
