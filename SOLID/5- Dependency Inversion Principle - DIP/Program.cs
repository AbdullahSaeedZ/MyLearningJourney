using _5__Dependency_Inversion_Principle___DIP.correct.Entities;
using _5__Dependency_Inversion_Principle___DIP.correct.Services;
using _5__Dependency_Inversion_Principle___DIP.wrong.Entities;
using _5__Dependency_Inversion_Principle___DIP.wrong.Services;

namespace _5__Dependency_Inversion_Principle___DIP;

class Program
{
    static void Main(string[] args)
    {
        // =====================================================================
        // Dependency Inversion Principle (DIP):
        // 1. High-level modules (classes) should not depend on low-level modules. Both should depend on abstractions.
        // 2. Abstractions should not depend on details. Details (concrete implementations) should depend on abstractions.
        //
        // What do "high-level" and "low-level" mean?
        // They are relative terms based on context and architectural distance from I/O:
        //   - High-level modules contain business rules and orchestration (e.g., Program -> JobApplicationManager).
        //   - Low-level modules handle infrastructure/mechanics (e.g., MailSender -> Logger -> StreamWriter file I/O).
        // Notice how a class can be BOTH depending on your perspective:
        //   - Compared to Program.cs, JobApplicationManager is a low-level detail.
        //   - Compared to MailSender and Logger, JobApplicationManager is the high-level orchestrator.
        //   - Compared to Logger, MailSender is higher-level, while Logger is the low-level detail.
        //
        // The Problem (Tight Coupling via `new`):
        // Whenever a class directly instantiates another service with the `new` keyword (like `new JobApplicationManager_wrong()`
        // or `new Logger_wrong()` inside a method), it hardcodes a dependency on that concrete detail.
        // If you later swap file logging for database logging, or SMTP email for SendGrid, you are forced to open
        // and modify every high-level class that called `new`.
        //
        // The Solution:
        // Both the caller (high-level) and the worker (low-level) must depend on an abstraction (an interface,
        // since no shared base implementation or state is needed here).
        // =====================================================================

        // --- 1. Violating DIP (Tightly coupled to concrete classes) ---
        JobApplicationManager_wrong applicationManager = new JobApplicationManager_wrong();
        Applicant_wrong applicant = new Applicant_wrong();

        applicant.FirstName = "Abdullah";
        applicationManager.AddApplication(applicant, 1);


        // --- 2. Applying DIP Step by Step ---
        // Step A: Decouple the variable type so Program depends on the IJobApplicationManager abstraction,
        // not the concrete JobApplicationManager class.
        IJobApplicationManager appManager = new JobApplicationManager(); // intentional error, to show mid steps

        // Step B: Move instance creation (`new`) out of the high-level caller to a dedicated boundary.
        // Two common techniques work together to achieve DIP in practice:
        //   1. Dependency Injection (DI): Passing dependencies into a class (e.g., via its constructor)
        //      instead of letting the class `new` them up internally (see JobApplicationManager).
        //   2. Factory Pattern: Centralizing object creation in a dedicated factory so the caller only sees
        //      the returned interface (see JobApplicationManagerFactory).
        IJobApplicationManager appManager1 = JobApplicationManagerFactory.Create();

        // Now Program.cs has zero knowledge of low level concrete service classes — it only interacts with IJobApplicationManager.
        // The factory can swap in a completely different implementation tomorrow without touching Program.cs.


        // --- What about `new Applicant()`? Why didn't we abstract it? ---
        // `Applicant` is a pure data model (entity) holding state, NOT a service containing replaceable behavior
        // or external infrastructure dependencies. Best practice in C# is to instantiate simple data models
        // directly with `new` rather than creating unnecessary `IApplicant` interfaces — unless behavioral
        // polymorphism is genuinely needed (like `DismissibleEmployee` in LSP lesson).
        //
        // Key Rule: Apply DIP to services and behavioral/infrastructure dependencies (managers services, mailers,
        // loggers, repositories), not plain data entities.
        Applicant applicant1 = new Applicant { FirstName = "Abdullah" };
        appManager1.AddApplication(applicant1, 1);
    }
}