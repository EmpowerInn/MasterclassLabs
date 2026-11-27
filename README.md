# The Complete Software Engineering Masterclass — Lab Code

Companion code for **The Complete Software Engineering Masterclass** by Peter K. Ciprian.
Every C# listing in the book is here as a ready-to-run project, together with the JavaScript,
SQL, Bicep and AWS SAM files used in the labs.

> *Bridging the gap between talent and opportunity.*

## What you need

- [.NET 10 SDK](https://dotnet.microsoft.com/download) and Visual Studio (or Visual Studio Code)
- Node.js LTS for the JavaScript chapters
- SQL Server Express or Developer edition for the database chapters
- An Azure subscription, an AWS account or AI provider API keys only for the labs in
  Chapters 40–43 that say so

## Getting started

```bash
git clone <this repository>
cd masterclass-labs
dotnet build src/ch02/HotelQuoteLab
dotnet run --project src/ch02/HotelQuoteLab
```

Open `MasterclassLabs.slnx` in Visual Studio to see every C# project grouped by part of the
book. Each project is self-contained, so you can also open a single folder.

## Labs by chapter

| Chapter | Title | Lab |
|---|---|---|
| 2 | Introduction to Software Engineering | HotelQuoteLab |
| 3 | Computational Thinking and Problem-Solving | ReservationOverlapLab |
| 4 | Algorithms and Pseudocode | CheapestRoomLab |
| 5 | Bubble Sort | BubbleSortLab |
| 6 | Merge Sort | MergeSortLab |
| 7 | FizzBuzz | FizzBuzzLab |
| 8 | Hash Maps and Sets | HashMapLab |
| 9 | Two Pointers | TwoPointersLab |
| 10 | Sliding Window | SlidingWindowLab |
| 11 | Binary Search | BinarySearchLab |
| 12 | Breadth-First and Depth-First Search | GraphTraversalLab |
| 13 | Dynamic Programming | DynamicProgrammingLab |
| 15 | Big O Notation and Algorithm Complexity | ComplexityLab |
| 16 | Arrays, Strings and Collections | RoomInventoryLab |
| 17 | JavaScript Fundamentals | JavaScriptBasics/lab.js |
| 18 | Advanced JavaScript and ES6+ | JavaScriptES6/lab.js |
| 19 | JavaScript Asynchronous Programming | JavaScriptAsync/lab.js |
| 20 | DOM Manipulation and Web Events | DomEvents/index.html |
| 21 | JavaScript Design Patterns | JavaScriptStrategy/lab.js |
| 22 | Knockout.js Fundamentals and MVVM | KnockoutBasics/index.html |
| 23 | Advanced Knockout.js and ASP.NET Integration | RoomApi |
| 24 | Frontend Comparison and Modernization | FrontendBaseline/index.html |
| 25 | Relational Database Design and Normalization | NormalizationLab.sql |
| 27 | Troubleshooting and Debugging .NET Applications | DebugLab, DebugLabFixed |
| 29 | SQL Server Profiler and Database Diagnostics | ProfilerLab.sql |
| 30 | SQL Server Indexes and Query Optimization | IndexLab.sql |
| 31 | SQL Joins and Execution Plan Optimization | JoinsLab.sql |
| 32 | Denormalization and Analytical Database Design | AnalyticsLab.sql |
| 33 | NoSQL Database Design and Architecture | reservation.json |
| 34 | Your First C# Console Application | AlgorithmLab |
| 35 | Browser and Framework Debugging | KnockoutDebug/viewmodel.js |
| 37 | Gang of Four Design Patterns | FactoryMethodLab, AbstractFactoryLab, BuilderLab, PrototypeLab, SingletonLab, AdapterLab, BridgeLab, CompositeLab, DecoratorLab, FacadeLab, FlyweightLab, ProxyLab, ChainOfResponsibilityLab, CommandLab, InterpreterLab, IteratorLab, MediatorLab, MementoLab, ObserverLab, StateLab, StrategyLab, TemplateMethodLab, VisitorLab |
| 38 | SOLID Principles | SolidSrpLab, SolidOcpLab, SolidLspLab, SolidIspLab, SolidDipLab |
| 39 | Stateless and Stateful API Architecture | StatelessApiLab, StatefulApiLab |
| 40 | Microsoft Azure: A Complete Tutorial | HotelFunctions, ReservationSender, BlobLab, AzureSqlLab, KeyVaultLab |
| 41 | Amazon Web Services: A Complete Tutorial | S3Lab, QuoteLambda, SqsLab, SecretsLab |
| 42 | Artificial Intelligence for Engineers: Claude, ChatGPT, DeepSeek and Perplexity | AiLab |
| 43 | How to Become an AI Orchestrator | AgentTeamLab |
| 44 | Windows Presentation Foundation (WPF) | HotelWpfLab |
| 45 | OPOS and POS Device Integration | DeviceSimulatorLab, OposDeviceDiscoveryLab (manual) |

## Automated checks

Every push runs the **build-labs** GitHub Actions workflow, which:

1. builds every C# project with the .NET 10 SDK (the WPF lab on a Windows runner);
2. runs each lab with a fixed result and compares its output with the expected output
   printed in the book; and
3. runs the Node.js labs the same way.

You can run the same checks locally:

```bash
python tools/build_all.py
python tools/check_outputs.py
```

NuGet package versions float to the latest stable release (`Version="*"`) so the code is
always tested against current libraries. Pin versions in your own projects.

## Cloud and AI labs

Labs in Chapters 40–43 contain placeholders such as `<your-namespace>`, `<server>` or
`hotel-receipts-pc01`. Replace them with the names of the resources you create. Keys and
secrets are **never** stored in code: the labs use your Azure or AWS sign-in, managed
identities, IAM roles or environment variables. `local.settings.json` is excluded by
`.gitignore`; copy `local.settings.sample.json` to create it.

Remember to delete cloud resources when you finish a lab — see the clean-up sections at the
end of Chapters 40 and 41.

## Feedback

Found a problem or have a suggestion? Open an issue in this repository.
