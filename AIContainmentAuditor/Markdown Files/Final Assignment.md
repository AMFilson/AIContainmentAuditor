I have been doing background research on this assignment since Saturday, December 11. This project that I'm building is actually a demo relating to some work I'm doing at my professional vocation. I work in cybersecurity, and 90% of my work is centered around governance, risk, and compliance. With my work, all the clients and customers that we deal with right now are especially concerned about AI and cyber attacks, since it's all over the news. We're seeing large institutions, large organizations, and enterprises being affected by this daily. That doesn't even remotely consider what's happening to smaller-scale organizations who don't have the same level of cybersecurity maturity as these larger organizations. As a result, the government, through the Canadian AI Safety Institution, has developed technical guidelines for AI agent containment. My goal here is to turn myself into an expert on these technical guidelines for AI agent containment, so that not only may I use these to supplement my work and drive new potential projects, deliverables, and revenue to my organization, but also position myself as an expert within this emerging niche. I may give myself the leverage to seek greater positions within my organization or external to my organization, where I may continue to develop my skills as an expert in AI, cybersecurity, and AI cybersecurity, so that I make myself an ideal candidate in multiple industries. With this thought in mind, one idea that I had was creating an AI agent containment sandbox auditing app: basically, a C# app that automates a structured set of containment probes, verifying the level of security being implemented in a system. That will allow an organization to implement AI into their workflow without creating vulnerabilities. This app will create a set of structured probes that check for the level of implementation security and the level of access that these AI agents will have for:

- file system rights
- outbound network access
- privilege escalation
- memory limits as well

It will then provide an output: a formatted audit table containing its findings. I believe this is ideal because I have reference material from the technical guidelines for AI agent containment that I said the Canadian AI Safety Institute has released, outlining explicit core security policies:

- least privilege
- default deny
- network isolation
- defense in depth
- verifiability
- human-in-the-loop qualifications

It explicitly discusses this, which also explicitly discusses both container hardening and the limits of standard Docker containers versus micro virtual machines.

 first things first, one large part of the research process for me was actually Docker itself. I have been completing this course (OOP2) through Windows using a virtual machine on my macbook for most of the semester thus far, but Docker Desktop on Windows, at least, relies on WSL2/Hyper-V (which is noticeably incompatible and buggy inside of a UTM virtual machine). I actually had to first install .NET 10 SDK for Mac and OrbStack rather than native Docker Desktop on my Mac as well, and find an alternative IDE solution rather than Visual Studio. 

in the end, I opted for JetBrains Rider since it is free for personal use, and they also have a student plan available for me to take advantage of, which I signed up for as part of the Github Student Developer Pack.

I also opted to use OrbStack rather than native Docker Desktop, simply because it's just a lighter alternative to Docker that runs much faster on Mac. Plus, personal use is free forever. Why not? Even the paid tier is still cheaper than Docker Desktop.

Also, I think this is very important for me, simply because, while I understand the concept of working in a virtual machine and the value of that experience, I do want to be able to natively work on my Mac for my full stack of applications, development tools, and programming. 

the fundamental basis for this application and its design will be two articles, as opposed to one. One that I'm using is going to be the Technical Guidelines for AI Agent Containment, developed by the Canadian AI Safety Institute and just recently released on November 28, 2026. I'm using this because this guideline provides explicit outlines and practical measures for organizations of all different sizes and industry backgrounds to implement AI agent containment systems and minimize AI safety risks within their organization, as well as any organizations they do business with and may contain, own, manage, or modify the sensitive or classified information being provided through their engagement. Additionally, I'm also relying upon an article from ISED called "What Information Should AI Evaluators Share?" It's a blog post, part of a series from members of the Network of Advanced AI Measurement, Evaluation, and Science, known as the AAIMES network, on the best practices for AI evaluations. The reason I'm using this is because I believe this will help to supplement the actual auditing and report aspect of this program, including sufficient details on:

- what is being tested
- how it's being tested
- the parameters being tested
- the methodology behind it
- any possible limitations, biases, and potential sources of error

It will also provide enough transparency for these businesses to gain meaningful insights from it, but not provide so much transparency that it's actually creating opportunities for individuals to radicalize themselves with this level of knowledge.

 all this is going in the pursuit of producing an MVP, which could serve as a valuable tool to support industries of all backgrounds and organizations of all sizes. My core desire coming into computer science and information technology is to pursue technology for the good and the benefit of humanity, and nothing less. 

 full disclosure: to build out something like this, I do not have the technical capacity, nor, frankly, the existing time at this stage, simply because I have been getting hammered by project after project.

Throughout this process, I did engage with AI to help me build, define working tree structure, and boilerplate, but through constant human-in-the-loop auditing, judgment, and revisions.

Throughout this process as well, I will share screenshots of my interactions with AI for full transparency. 

![](Pasted%20image%2020261218051505.png)

![](Pasted%20image%2020261218051551.png)
![](Pasted%20image%2020261218051709.png)

initially, I was provided an initial working tree, but after supplementing with additional background resources, I was proposed a much more complex one. 

Initial Working Tree
![](Pasted%20image%2020261218052443.png)

2nd Draft Working Tree
![](Pasted%20image%2020261218052803.png)
another thing that I really loved about this process of building this application thus far is this: given the level of context that I provided and the stage that I provided this context in, the AI agent that I was using to assist me in the development process was able to identify key areas where we could implement object-oriented programming principles to optimize the application and produce opportunities where the application actually aligns with business use cases to save time on programming, to save time on redundancy and repeated lines of code as well.

Chosen Working Tree:
![](Pasted%20image%2020261218061434.png)
