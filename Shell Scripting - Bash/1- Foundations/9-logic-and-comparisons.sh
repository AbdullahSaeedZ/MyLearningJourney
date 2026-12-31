#!/usr/bin/env bash

# ==============================================================================
# Lesson 9: Logical Operators & Comparisons
# - Prefer [[ ... ]] in Bash (keyword: safer quoting, supports && / || inside).
# - Use 'test' / [ ... ] only for strict POSIX 'sh' portability.
# - Exit codes are inverted vs C#: 0 = true (success), 1 = false (failure).




# 1. Short-circuit logic (&&, ||, !)
# LOGICAL OPERATORS:
#   &&   = AND  (run right side only if left side succeeds / exits 0)
#   ||   = OR   (run right side only if left side fails / exits non-zero)
#   !    = NOT  (negates the exit code: 0 becomes 1, non-zero becomes 0)
# Note: ';' ignores exit codes and runs the next command regardless.
true && echo "AND ran (left side succeeded)"
false || echo "OR ran (left side failed)"
! false && echo "NOT flipped false to true"

echo ""




# 2. Numeric comparisons (-eq, -ne, -gt, -ge, -lt, -le)
# NUMERIC OPERATORS (for integers inside [[ ... ]] or test / [ ... ]):
#   -eq  = equal to                    (C#: ==)
#   -ne  = not equal to                (C#: !=)
#   -gt  = greater than                (C#: >)
#   -ge  = greater than or equal to    (C#: >=)
#   -lt  = less than                   (C#: <)
#   -le  = less than or equal to       (C#: <=)
a=10
b=2

[[ $a -eq 10 ]]; echo "10 -eq 10: $?"   # 0 (true)
[[ $a -ne $b ]]; echo "10 -ne 2:  $?"   # 0 (true)
[[ $a -gt $b ]]; echo "10 -gt 2:  $?"   # 0 (true)
[[ $a -ge 10 ]]; echo "10 -ge 10: $?"   # 0 (true)
[[ $b -lt $a ]]; echo "2  -lt 10: $?"   # 0 (true)
[[ $b -le 2  ]]; echo "2  -le 2:  $?"   # 0 (true)




# Arithmetic context (( ... )) — C#-style operators for integers
# Lets you use C#-style symbols (==, !=, >, >=, <, <=) safely for integers.
(( a > b )); echo "(( 10 > 2 )): $?"    # 0 (true)

# Gotcha: '>' inside [[ ]] is STRING (alphabetical) comparison, NOT numeric!
[[ 10 > 2 ]]; echo "String '10' > '2': $?"   # 1 (false — '1' comes before '2')

echo ""




# 3. String comparisons (=, ==, !=, <, >, -z, -n)
# STRING OPERATORS (inside [[ ... ]] or test / [ ... ]):
#   =    = equal to (POSIX & Bash)
#   ==   = equal to (Bash [[ ... ]]; also supports glob patterns like *.sh)
#   !=   = not equal to
#   <    = less than (alphabetical / ASCII order)
#   >    = greater than (alphabetical / ASCII order)
#   -z   = zero length (string is empty: "")
#   -n   = non-zero length (string is NOT empty)
name="abdullah"
empty=""

[[ "$name" == "abdullah" ]]; echo "name == abdullah: $?"   # 0 (true)
[[ "$name" != "fahad"    ]]; echo "name != fahad:    $?"   # 0 (true)
[[ "apple" < "banana"    ]]; echo "apple < banana:   $?"   # 0 (true)
[[ -z "$empty"           ]]; echo "-z (is empty):    $?"   # 0 (true)
[[ -n "$name"            ]]; echo "-n (not empty):   $?"   # 0 (true)

echo ""


# 4. POSIX 'test' / [ ... ] equivalents (spaces inside [ ] are mandatory)
test 5 -gt 4; echo "test 5 -gt 4: $?"   # 0 (true)
[ 5 -gt 4 ]; echo "[ 5 -gt 4 ]: $?"     # 0 (true)