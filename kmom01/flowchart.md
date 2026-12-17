```mermaid

flowchart LR

    A([Start]) --> B[Skapa spelare]
    B --> C[Kasta fem tärningar]
    C --> D{Visar någon tärning 1?}
    D -->|Ja| E[Förlora rundans poäng]
    D -->|Nej| F[Summera poängen]
    F --> G{Kasta igen eller stanna?}
    G -->|Kasta igen| C
    G -->|Stanna| H[Spara poängen]
    E --> I{Har spelaren 100 poäng?}
    H --> I
    I -->|Nej| C
    I -->|Ja| J([Slut])
    ```