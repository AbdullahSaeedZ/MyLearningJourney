#!/usr/bin/env bash

# ==============================================================================
# Lesson 12: Functions
# C# mental model: similar to static methods, with two key differences:
#   1. 'return' only returns an exit code (0-255), NOT data/strings/objects.
#      To pass data back, 'echo' it to stdout and capture with $(func_name).
#   2. Calling order matters: a function must be defined before it is CALLED.
#      (Defining A before B works as long as B is defined before A is called.)
#
# Naming tip: Avoid shell keywords/commands (e.g., 'test', 'ls', 'date').
# Use descriptive snake_case names like 'log_message' or 'check_service'.
# ==============================================================================

# Form 1 (Recommended — POSIX portable, works in Bash and sh)
say_hello() {
    echo "hello"
}

# Form 2 (Bash extension — 'function' keyword is optional)
function say_hello_again {
    echo "hello again"
}

# Form 3 (Bash extension — 'function' keyword + parentheses)
function with_return() {
    echo "With Return"
    print_timestamp          # Calls another function (must be defined before execution)
    return 0                 # Exit status: 0 = success, 1-255 = failure
}

print_timestamp() {
    echo "date is: $(date)"
}

# Calling functions — just use the name (NO parentheses, NO echo $(...))
say_hello
say_hello_again
with_return
echo "with_return exit code: $?"

# When to use $(...): only to capture output into a variable or string
timestamp_output=$(print_timestamp)
echo "Captured -> $timestamp_output"