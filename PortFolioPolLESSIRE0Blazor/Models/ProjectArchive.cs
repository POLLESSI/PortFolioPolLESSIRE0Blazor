namespace PortFolioPolLESSIRE0Blazor.Models;

// Editorial content compiled into the Blazor application (like the home page).
// The eight JSON datasets authenticated by ML-DSA-87 remain unchanged.
// This archive is outside the scope of the detached data signature.
internal static class ProjectArchive
{
    // Renseigner ProjectUrl ici lorsque le dépôt d’origine sera disponible.
    internal static ArchiveEntry Mastermind { get; } = new(
        "Mastermind — Jeu de déduction en Python 3",
        "Mastermind — A deduction game in Python 3",
        "Printemps 2020 | EICA, Auvelais",
        "Spring 2020 | EICA, Auvelais",
        [
            "Pendant le premier confinement, j’ai développé ce jeu en console entièrement en Python 3 dans le cadre de ma formation de technicien programmeur à l’EICA d’Auvelais.",
            "Le joueur devait retrouver une combinaison secrète de couleurs. J’ai utilisé random.sample() pour tirer les couleurs au hasard et plusieurs compteurs pour évaluer chaque proposition."
        ],
        [
            "During the first COVID-19 lockdown, I built this console game entirely in Python 3 as part of my programming course at EICA in Auvelais.",
            "The player had to deduce a hidden sequence of colours. I used random.sample() to select the colours at random and several counters to evaluate each guess."
        ]);

    internal static IReadOnlyList<ArchiveSection> Sections { get; } =
    [
        new ArchiveSection("Projets actuels et sélectionnés", "Current and selected projects",
        [
            new ArchiveEntry(
                "RailSafe Simulator — Démonstrateur de surveillance et de vérification ferroviaires",
                "RailSafe Simulator — Railway Monitoring & Verification Demonstrator",
                "Décembre 2026 – aujourd’hui | Projet indépendant en développement",
                "December 2026 – present | Independent project, in development",
                ["Conception d’un démonstrateur pédagogique non opérationnel de surveillance ferroviaire et de vérification logicielle. L’architecture prévue couvre la simulation de capteurs ferroviaires, les anomalies et les pertes de communication, la surveillance en temps réel, la journalisation d’audit, la traçabilité des exigences et la vérification logicielle.",
                    "Périmètre prévu : C#, .NET, Blazor, SignalR, Clean Architecture et tests automatisés."],
                ["Design of a non-operational educational railway monitoring and software verification demonstrator. The planned architecture covers simulated railway sensors, anomaly and communication-loss scenarios, real-time monitoring, audit logging, requirements traceability and software verification.",
                    "Planned/design scope: C#, .NET, Blazor, SignalR, Clean Architecture and automated testing."]),
            new ArchiveEntry(
                "EconomicTrendsPolLESSIRE — Plateforme d’analyse financière assistée par IA",
                "EconomicTrendsPolLESSIRE — AI-powered financial analytics platform",
                "Septembre 2026 – aujourd’hui | Projet indépendant en développement",
                "September 2026 – present | Independent project, in development",
                ["Conception et développement d’une plateforme d’analyse des marchés financiers en temps réel et de simulation de stratégies d’investissement. L’architecture associe Clean Architecture, CQRS, .NET/C#, SQL Server, SignalR, des pipelines d’ingestion de données financières, des indicateurs techniques et une IA locale avec Mistral, Ollama et FastAPI/Python. L’intégration de Rust est prévue pour les calculs intensifs, le backtesting et la détection d’anomalies de marché. Le projet privilégie la cybersécurité, l’évolutivité et le traitement des données en temps réel."],
                ["Design and development of a platform for real-time financial market analysis and investment strategy simulation. The architecture combines Clean Architecture, CQRS, .NET/C#, SQL Server, SignalR, financial-data ingestion pipelines, technical indicators and local AI integration with Mistral, Ollama and FastAPI/Python. Rust integration is planned for high-performance computation, backtesting and market anomaly detection. The project emphasises cybersecurity, scalability and real-time data processing."],
                "https://github.com/POLLESSI/EconomicTrendsPolLESSIRE.API"),
            new ArchiveEntry(
                "OutZen — Assistant touristique intelligent en temps réel",
                "OutZen — AI-powered real-time tourist assistant",
                "Avril 2025 – aujourd’hui | Hackathon et développement continu",
                "April 2025 – present | Hackathon project and continued development",
                ["Lors du Citizen of Wallonia 2025 (4–6 avril), l’équipe OutZen a développé une application de recommandations touristiques utilisant SQL Server, une API REST ASP.NET Core avec opérations CRUD, Dapper, SignalR et GPT-4o-mini. Les suggestions tiennent compte de l’affluence, du trafic et de la météo. L’équipe a collaboré à partir de méthodes de brainstorming et a obtenu le Prix Datas et le Prix WallonieEnPoche.",
                    "Depuis le 6 avril 2025, le développement s’est poursuivi avec la résilience via Polly, les cartes interactives Leaflet, les pipelines de données de trafic (ODWB), la météo (OpenWeather) et l’exploration de données d’antennes mobiles pour estimer l’affluence ou le trafic. Le projet comprend également une IA locale via Mistral et Ollama, Blazor, FastAPI et des travaux d’intégration de MongoDB."],
                ["At Citizen of Wallonia 2025 (4–6 April), the OutZen team developed a tourist recommendation application using SQL Server, an ASP.NET Core REST API with CRUD operations, Dapper, SignalR and GPT-4o-mini. Recommendations were tailored to crowd levels, traffic conditions and weather for visitors planning a tourist activity. The team used collaborative brainstorming techniques and received both the Prix Datas and WallonieEnPoche awards.",
                    "Since 6 April 2025, continued development has included resilience with Polly, interactive Leaflet maps, traffic-data pipelines (ODWB), weather-data integration (OpenWeather), and exploration of mobile-network antenna data for crowd or traffic estimation. The platform also incorporates local AI with Mistral and Ollama, Blazor, FastAPI and MongoDB integration work."],
                "https://github.com/POLLESSI/Citizenhackathon2025.API")
        ]),
        new ArchiveSection("Hackathons et développement full-stack", "Hackathons and full-stack development",
        [
            new ArchiveEntry(
                "TagAndGo — Poursuite du développement",
                "TagAndGo — continued development",
                "Mars 2024 – avril 2025",
                "March 2024 – April 2025",
                ["Poursuite du développement du projet TagAndGo pour MollemGeek, avec un accent sur Angular."],
                ["Continued development of the TagAndGo project for MollemGeek, with a focus on Angular."]),
            new ArchiveEntry(
                "Citizen of Wallonia 2024 — Événements et activités géolocalisés",
                "Citizen of Wallonia 2024 — Geolocated events and activities",
                "15–17 mars 2024",
                "15–17 March 2024",
                ["Développement d’une application en collaboration avec Technofutur TIC et MollemGeek pour découvrir, géolocaliser et promouvoir des événements et activités spontanés à Bruxelles et ailleurs en Belgique. Les utilisateurs pouvaient voter et partager leurs avis.",
                    "Technologies : SQL Server, ASP.NET Core, Angular."],
                ["Developed an application in collaboration with Technofutur TIC and MollemGeek for discovering, geolocating and promoting spontaneous events and activities in Brussels and elsewhere in Belgium. Users could vote and share opinions.",
                    "Technologies: SQL Server, ASP.NET Core, Angular."]),
            new ArchiveEntry(
                "Projet pré-hackathon — Sécurité du quartier",
                "Pre-hackathon neighbourhood safety project",
                "Février – mars 2024",
                "February – March 2024",
                ["Développement d’un prototype explorant les statistiques issues de smartphones pour aider à évaluer la sécurité d’un quartier lors d’un trajet à pied vers un véhicule après des cours du soir, dans le cadre d’une initiative pré-hackathon impliquant Technofutur TIC."],
                ["Developed a prototype exploring smartphone-based statistics to help assess neighbourhood safety when travelling to a parked car after evening classes, as part of a pre-hackathon initiative involving Technofutur TIC."]),
            new ArchiveEntry(
                "Base de données des grottes belges — Poursuite du développement",
                "Belgian caves database — continued development",
                "Novembre 2023 – juin 2024",
                "November 2023 – June 2024",
                ["Poursuite du développement de la base de données des grottes belges."],
                ["Continued development of the database for Belgian caves."]),
            new ArchiveEntry(
                "Exercices full-stack et indexation des grottes belges",
                "Full-stack development exercises and Belgian caves indexing",
                "Juin – novembre 2023 | Technofutur TIC",
                "June – November 2023 | Technofutur TIC",
                ["Développement d’un jeu 2048 et d’applications ASP.NET Core avec Blazor et Angular.",
                    "Utilisation de SignalR (WebSockets) pour l’inscription des utilisateurs, les identifiants, les jetons et la messagerie en temps réel.",
                    "Développement d’une application d’indexation des grottes belges avec SQL Server, une API ASP.NET Core et ADO.NET, ainsi qu’un frontend Blazor. Elle couvre les informations géographiques, juridiques, de propriété, scientifiques et bibliographiques."],
                ["• Developed a 2048 game and ASP.NET Core applications with Blazor and Angular.",
                    "• Used SignalR (WebSockets) for user registration, identifiers, tokens and real-time messaging.",
                    "• Developed a Belgian caves indexing application using SQL Server, an ASP.NET Core API with ADO.NET and a Blazor frontend, covering geographic, legal, ownership, scientific and bibliographic information."]),
            new ArchiveEntry(
                "Citizen of Wallonia 2023 — Bewapp",
                "Citizen of Wallonia 2023 — Bewapp",
                "10–12 mars 2023 | Charleroi",
                "10–12 March 2023 | Charleroi",
                ["Développement pour Bewapp d’une application avec SQL Server et ASP.NET MVC permettant de géolocaliser les poubelles, cendriers et toilettes publiques en réalité augmentée, et de signaler les incidents dans l’espace public tels que les dépôts sauvages et le vandalisme des conteneurs."],
                ["Developed an application for Bewapp using SQL Server and ASP.NET MVC to geolocate waste bins, ashtrays and public toilets in augmented reality, and to report public-space incidents such as illegal waste dumping and container vandalism."]),
            new ArchiveEntry(
                "Laboratoire de développement — Architecture logicielle",
                "Software Architecture development lab",
                "Octobre 2022 – avril 2023 | Technofutur TIC, Gosselies",
                "October 2022 – April 2023 | Technofutur TIC, Gosselies",
                ["Développement de plusieurs applications C# et ASP.NET :",
                    "• Gestion d’une école.",
                    "• Gestion d’une entreprise commerciale : clients, marchandises et factures.",
                    "• Vidéothèque ASP.NET MVC.",
                    "• Liste de tâches.",
                    "• Application du patron de conception Mediator (MediatR) pour fournir des réponses selon l’utilisateur.",
                    "• Inscription de participants à une activité, avec le patron Unit of Work (projet final de la formation d’architecte logiciel)."],
                ["Developed several C# and ASP.NET applications, including:",
                    "• School-management application.",
                    "• Commercial-company management application for customers, merchandise and invoices.",
                    "• ASP.NET MVC film-library application.",
                    "• To-do list application.",
                    "• Application applying the Mediator design pattern (MediatR) to deliver different responses depending on the user.",
                    "• Activity participant registration application using the Unit of Work design pattern (final software architecture training project)."])
        ]),
        new ArchiveSection("Fondamentaux de programmation", "Programming foundations",
        [
            new ArchiveEntry(
                "Sharkarium — Simulation d’organismes vivants",
                "Sharkarium — organism simulation",
                "Septembre – octobre 2022 | Technofutur TIC",
                "September – October 2022 | Technofutur TIC",
                ["Développement d’une simulation d’organismes vivants en utilisant les techniques de programmation C#."],
                ["Developed a simulation of living organisms using C# programming techniques."]),
            new ArchiveEntry(
                "Heroes vs Monster — Jeu en console",
                "Heroes vs Monster — console game",
                "Août – septembre 2022 | Technofutur TIC",
                "August – September 2022 | Technofutur TIC",
                ["Création d’un jeu en console C# appliquant la programmation orientée objet et l’héritage."],
                ["Created a C# console game applying object-oriented programming and inheritance."]),
            new ArchiveEntry(
                "Formule 1 — Exercice de prédiction",
                "Formula 1 prediction exercise",
                "Juillet – août 2022 | Technofutur TIC",
                "July – August 2022 | Technofutur TIC",
                ["Création d’une application C# en console pour prédire les résultats de courses de Formule 1 à partir de la longueur du circuit et des temps au tour du Grand Prix précédent."],
                ["Created a C# console application for predicting Formula 1 race results using track length and lap times from a previous Grand Prix."]),
            new ArchiveEntry(
                "Automatisation d’envoi d’e-mails en VBA",
                "VBA email automation",
                "Février – mars 2021",
                "February – March 2021",
                ["Développement d’une application VBA d’envoi d’e-mails via Outlook à partir d’une liste de contacts tenue dans Excel."],
                ["Developed a VBA application to send emails through Outlook using a contact list maintained in Excel."]),
            new ArchiveEntry(
                "Application de réservation de repas lors d’événements",
                "Event meal reservation application",
                "Juin – août 2020 | EICA, Auvelais",
                "June – August 2020 | EICA, Auvelais",
                ["Développement d’une application web de réservation de repas lors d’événements avec Python, Django, MySQL et PostgreSQL, comme projet final de la formation de technicien programmeur."],
                ["Developed a web application for reserving meals at events using Python, Django, MySQL and PostgreSQL, as a final programmer technician training project."]),
            Mastermind,
            new ArchiveEntry(
                "Exercice de programmation de type Flappy Bird",
                "Flappy Bird-style programming exercise",
                "Octobre 2019 – janvier 2020 | EICA, Auvelais",
                "October 2019 – January 2020 | EICA, Auvelais",
                ["Création d’un exercice Python inspiré du principe d’un jeu d’oiseau et d’obstacles."],
                ["Created a Python programming exercise inspired by the mechanics of a bird-obstacle game."])
        ])
    ];
}

internal sealed record ArchiveSection(
    string TitleFr,
    string TitleEn,
    IReadOnlyList<ArchiveEntry> Entries);

internal sealed record ArchiveEntry(
    string TitleFr,
    string TitleEn,
    string PeriodFr,
    string PeriodEn,
    IReadOnlyList<string> DescriptionFr,
    IReadOnlyList<string> DescriptionEn,
    string? ProjectUrl = null);

