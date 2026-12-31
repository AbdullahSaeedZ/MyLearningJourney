#!/usr/bin/env bash

# ==============================================================================
# Lesson 5: Variables, Types, and Constants
# Default behavior: EVERYTHING in Bash is an untyped string until evaluated
# in an arithmetic context. Undefined variables silently expand to "" (empty).
# ==============================================================================

# 1. Plain strings (default) — NO spaces allowed around '='
name="abdullah"
declare name1="fahad"          # 'declare' without flags is identical to plain assignment

echo "$name"
echo "$name1"



# 2. Integers (-i) — Bash has NO 'integer' or 'string' type keywords
declare -i num=10              # -i forces arithmetic evaluation on assignment
num=num+5                      # Evaluates to 15 (no $ needed inside arithmetic context)
echo "num (-i): $num"

num="not-a-number"             # Does NOT throw; non-numeric strings silently coerce to 0
echo "num after text: $num"

# Contrast with a plain (untyped) variable:
plain=10
plain=plain+5                  # Treated as literal text -> "plain+5"
echo "plain (no -i): $plain"



# 3. Constants / read-only (-r) — behaves like 'readonly' / 'const' in C#
# Scope note: A readonly variable stays locked for the lifetime of the SAME Bash session.
#   - Normal run (./script.sh twice): starts a fresh Bash session each time -> NO error.
#   - Same Bash session (e.g., running the same code twice in one terminal or Jupyter):
#     re-running hits 'declare -r PORT=5000' again and throws:
#     bash: PORT: readonly variable
declare -r PORT=5000           # Same as: readonly PORT=5000
echo "PORT: $PORT"
# PORT=8080                    # Fails with: bash: PORT: readonly variable



# 4. Exporting to child processes (-x)
declare -x APP_ENV="dev"       # Same as: export APP_ENV="dev"
echo "APP_ENV: $APP_ENV"

# 5. Quoting rules — always double-quote "$var" by default
echo "Double quotes expand: $name"     # Safe: prevents word splitting & globbing
echo 'Single quotes literal: $name'    # Disables expansion completely
echo "Braced delimiter: ${name}_api"   # Needed when text immediately follows var name