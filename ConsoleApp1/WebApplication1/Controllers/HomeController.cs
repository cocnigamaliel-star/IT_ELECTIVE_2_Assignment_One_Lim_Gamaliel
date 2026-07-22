using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    public IActionResult Privacy()
    {
        return View();
    }
    public IActionResult About()
    {
        ViewData["Title"] = "About Me";

        ViewData["Paragraph1"] = "I am a forward-thinking student and developer based in Muntinlupa, currently pursuing a Bachelor of Science in Information Technology at Lyceum of Alabang. My technical milestones include building full-stack web applications and deploying scalable APIs.";

        ViewData["Paragraph2"] = "I aim to become a Lead Software Engineer, specializing in full-stack cloud development and machine learning integration. Outside of coding, I am an avid trail runner and amateur landscape photographer. These creative, active hobbies keep me grounded and energized, preventing burnout and fueling my problem-solving skills when tackling complex software architecture.";

        return View();
    }
    public IActionResult Skills()
    {
        ViewData["Title"] = "Skills";

        ViewData["CardTitle1"] = "Languages";
        ViewData["CardText1"] = "Java, C++, C#, Python, VBA";

        ViewData["CardTitle2"] = "Web Tech";
        ViewData["CardText2"] = "HTML, CSS, ASP.NET Core MVC";

        ViewData["CardTitle3"] = "Databases";
        ViewData["CardText3"] = "Microsoft Access";

        ViewData["CardTitle4"] = "Tools";
        ViewData["CardText4"] = "Visual Studio, Git/GitHub, Figma, Cisco Packet Tracer, Adobe Photoshop, Blender";

        return View();
    }
    public IActionResult Projects()
    {
        ViewData["Title"] = "Projects";

        // Project 1
        ViewData["ProjectTitle1"] = "Student Management System – Procedural Core";
        ViewData["ProjectDescription1"] = "A modular console application implementing procedural programming fundamentals to record student profiles, evaluate course grade averages, and track academic performance metrics.";
        ViewData["ProjectTech1"] = "C#";
        ViewData["ProjectLink1"] = "https://github.com/cocnigamaliel-star/BSIT31E1_PRELIM_H1_LIM_GAMALIEL.git";

        // Project 2
        ViewData["ProjectTitle2"] = "File Ingestion Engine";
        ViewData["ProjectDescription2"] = "An extensible backend processing utility implementing the Strategy and Factory Creational design patterns to streamline multi-format file parsing, character stream transformations, and structural schema validation workflows.";
        ViewData["ProjectTech2"] = "C#";
        ViewData["ProjectLink2"] = "https://github.com/cocnigamaliel-star/BSIT31E1_PRELIM_H2_Lim_Gamaliel.git";

        // Project 3
        ViewData["ProjectTitle3"] = "FizzBuzz Logic Evaluation";
        ViewData["ProjectDescription3"] = "An algorithmic console application demonstrating control flow architecture, nested conditional branching, and modulo arithmetic evaluations to track sequential numeric outputs.";
        ViewData["ProjectTech3"] = "C#";
        ViewData["ProjectLink3"] = "https://github.com/cocnigamaliel-star/BSIT31E3_PRELIM_A1_-Lim_Gamaliel-.git";

        // Project 4
        ViewData["ProjectTitle4"] = "Console Calculator Engine";
        ViewData["ProjectDescription4"] = "An interactive console application demonstrating continuous event-loop processing, type-conversion validation, error handling for mathematical boundary limitations, and conditional arithmetic evaluation logic.";
        ViewData["ProjectTech4"] = "C#";
        ViewData["ProjectLink4"] = "https://github.com/cocnigamaliel-star/BSIT31EE1_PRELIM_A2_Lim_Gamaliel.git";

        // Project 5
        ViewData["ProjectTitle5"] = "Http Client Starter";
        ViewData["ProjectDescription5"] = "A minimalist ASP.NET Core Web API initialization script configuring the dependency injection container, foundational service frameworks, middleware HTTP request routing pipelines, and secure controller endpoints.";
        ViewData["ProjectTech5"] = "C#, JSON";
        ViewData["ProjectLink5"] = "https://github.com/cocnigamaliel-star/BSIT31E1_A3_LIM_GAMALIEL.git";

        // Project 6
        ViewData["ProjectTitle6"] = "Transport Polymorphism Challenge";
        ViewData["ProjectDescription6"] = "An object-oriented test harness verifying class hierarchy inheritance, multiple interface implementation, factory-based abstraction instantiation, and runtime polymorphic method behavior across disparate domain entities.";
        ViewData["ProjectTech6"] = "C#";
        ViewData["ProjectLink6"] = "https://github.com/cocnigamaliel-star/BSIT_31E1_PRELIM_Q1_Lim_Gamaliel.git";

        return View();
    }
    public IActionResult Contact()
    {
        ViewData["Title"] = "Contact Information";

        ViewData["Email"] = "cocnigamaliel@gmail.com";
        ViewData["Mobile"] = "+63 908 992 1097";

        ViewData["GitHubUrl"] = "https://github.com/cocnigamaliel-star";
        ViewData["GitHubText"] = "github.com/cocnigamaliel-star";

        ViewData["FacebookUrl"] = "https://www.facebook.com/gamaliel.lim.1#";
        ViewData["FacebookText"] = "facebook.com/profile";

        ViewData["Resume"] = "~/resume.pdf";
        ViewData["ResumeName"] = "Lim, Resume.pdf";

        return View();
    }
    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}