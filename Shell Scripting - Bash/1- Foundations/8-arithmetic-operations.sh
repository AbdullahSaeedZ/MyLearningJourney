#!/usr/bin/env bash

# ==============================================================================
# Lesson 8: Arithmetic Operations
# - Prefer $(( ... )): built-in (no subprocess), POSIX-standard, INTEGER-ONLY
#   (division truncates toward zero, like C# int / int).
# - Use 'bc' (Basic Calculator): external tool (spawns a process) for decimals.
# - Avoid 'expr': legacy external tool (ShellCheck SC2003); brittle syntax.
# - Be consistent—don't mix styles for the same kind of math in one script.
# ==============================================================================

num=5

# 1. Preferred: Arithmetic expansion $(( ... )) (built-in, integer-only)
echo "Addition:       $((num + 6))"     # 11
echo "Subtraction:    $((num - 2))"     # 3
echo "Multiplication: $((num * 3))"     # 15 (no need to escape '*')
echo "Division (int): $((num / 2))"     # 2  (truncates decimal!)
echo "Modulo:         $((num % 2))"     # 1
echo "Power:          $((num ** 2))"    # 25 (Bash extension)

result=$((num * 10))
echo "Stored result:  $result"

echo ""

# 2. Legacy (avoid): 'expr' (external process, requires spaces & escaping '*')
expr "$num" + 6                         # 11
expr "$num" \* 3                        # 15

echo ""

# 3. Decimals: 'bc' (external Basic Calculator)
echo "$num + 6" | bc                    # 11
echo "scale=2; $num / 2" | bc           # 2.50 ('scale' sets decimal places)