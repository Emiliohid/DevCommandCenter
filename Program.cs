using DevCommandCenter.Menyer;
using DevCommandCenter.Tjanster;

JsonService jsonService =
    new();

ProjectService projectService =
    new(jsonService);

KnowledgeService knowledgeService =
    new();

CommandService commandService =
    new();

ProjectMenu projectMenu =
    new(
        projectService,
        commandService);

KnowledgeMenu knowledgeMenu =
    new(
        knowledgeService);

MainMenu mainMenu =
    new(
        projectMenu,
        knowledgeMenu);

mainMenu.Run();
