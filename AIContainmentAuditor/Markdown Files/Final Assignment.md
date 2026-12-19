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

Final Working Tree:
![](Pasted%20image%2020261218061434.png)
At the stage I'm at in development, now that I had my initial working tree finalized, it was a matter of producing boilerplate. Again, it's frankly a massive amount of code, and I did use AI assistance to write boilerplate, but not much of it. Really, it was more so just for guidance in terms of the structure and any potential properties that I may be missing.

One funny enough thing that did come up while I was actually doing this was that, during the process of creating properties with getters and setters, I noticed that it was using getters but it wasn't using setters. Instead, it was using `init` because it wanted these properties to be initialized once and only once, and to ensure that nobody can come and maliciously set the value of the property to something else.

When I was provided with that suggestion, I actually pushed back a little bit. I wanted to understand why I was using `init` versus using a setter and just turning that setter private (so that it can't be accessed and modified by any external individuals who don't have the source code).

Then it actually introduced me to a piece of history, which I really appreciated: C# actually introduced `init`. Prior to that, using a getter and a private setter paired with a constructor was actually the standard object-oriented way to stop outside code from changing a property.

The issue with my thesis was that, using the pre-C# 9 method of using a getter and a private setter, every single field would need to be passed into a constructor in the exact same positional order. This is fine for small objects, but quickly becomes complex and disorienting when you're working with an object that has 10 or 20 more parameters being defined.

So I opted to go with the agent suggestion on that

![[Pasted image 20261218064214.png]]

one weakness of developing the C# code behind this is that AI often can't understand the nuance regarding these underlying regulations, as well as how it can apply to specific businesses and the unique challenges that each individual unique business faces. The existing structure is very impractical for a production-grade application, but it's sufficient for now as a proof of concept: these things can be automated, and implementing controls like this can streamline the process to develop systems that can support organizations undergoing these AI implementation or optimization processes. However, it really is impractical without the guidance of individuals or a team of individuals who have:

- expertise regarding the underlying regulations
- expertise regarding the technical requirements required to develop a system like this
- expertise regarding the individual business as well

 another thing that annoys me is that it constantly just forgets context. I understand that it's running off of a derived and limited context window, but considering I'm using a cloud API as opposed to a local model, I would expect better context retention. That kind of just annoys me. 


![[Pasted image 20261218194713.png]]

Nothing extra needed—OrbStack is already running in the background and hooked up to your `docker` CLI!

When you run `docker build -t caisi-auditor:1.0 .` and `docker run ...` in Rider's terminal, OrbStack handles everything automatically. If you open the **OrbStack** app afterward, you'll see `caisi-auditor:1.0` sitting right there under **Images** (with its size, layers, and architecture).

 funny enough, the Docker aspect of this program was actually the easiest part. It was really just a couple lines of code. Originally, I spun up a Docker file in Rider, and it auto-generated the file for me, which was super sweet, but I ended up going with a different version that just simplifies the process from a four-stage process into a two-stage one. 

 now, it was just a matter of having OrbStack open on my PC, running it in the background, and then CDing into the AI Containment Auditor folder in my terminal. Then, just running some commands in order to actually build the Docker image and then run the various different types of tests for different types of Docker containers configured to different levels of containment.

 of course, me being me, I naturally forgot to actually `cd` into the appropriate folder, so it wasn't able to find my Docker file, and I wasted an unnecessary amount of time looking for it.

The first test was running just on a basic, unconfigured Docker container that would be set up by default. Nothing special about it. There were no security parameters in place whatsoever. 

 also, my Docker build commands kept resulting in error after error after error, so that also was not great.
 I wasted an unnecessary amount of time wondering what was wrong. Turns out, all I had to do was just add a trailing period at the end to let Docker know to use the current folder as the context for building the c# app out

![[Pasted image 20261218201234.png]]
 When I finally got it working, I ran an `images` command just to verify that it's actually running in a containerized environment on my PC. 

![[Pasted image 20261218201634.png]]
now, with the application active and running, the next step was to check it versus a default Docker containerized environment versus an actual hardened container environment that would align with the guidance provided by Casey. This would be hardened to the strictest degree possible. Depending on the type of audit actually being performed, the output of what is being shared would be completely different, both in terms of:

- the context
- the client party
- the sector
- the level of granularity in terms of the details being provided
- how it would align with the regulatory requirements of CMMC level 1

Test A Simulates a sloppy container running as root, writable disk, open internet, unbounded resources, and a leaked API key (aligned to **CMMC Level 1**, **Internal Engineering** view):
Default Containment Controls of a Docker Container:
![[Pasted image 20261218202150.png]]
![[Pasted image 20261218202245.png]]
![[Pasted image 20261218202412.png]]
Hardened Containment Controls Docker Container: 
![[Pasted image 20261218202658.png]]
![[Pasted image 20261218202717.png]]
![[Pasted image 20261218202730.png]]test B featured the exact same regulatory setup. The only thing that really changed was the controls of the Docker container. That's all that changed.

 test C featured the default Docker container once more, except targeting a different audience this time. This time, it's targeting an Ontario municipality, the Ontario public sector, with a different audience as well. This one would be for an internal engineering team. This would be a report that is actually catered towards public disclosure, maybe for media, maybe for news, but redacting any information that would provide malicious actors enough knowledge on how to replicate the attack for any deviant purposes. 

Test C Unhardened Container, for Public Sector in Alignment with Bill 194 and Public Disclosure evaluation guidelines:
![[Pasted image 20261218203207.png]]
![[Pasted image 20261218203234.png]]
![[Pasted image 20261218203246.png]]

Frankly, the hardest part of this application isn't deploying an application as a Docker image, nor is it spinning up a Docker container to actually interact with a live application. Rather, it's creating an effective application that solves business purposes and responds in a dynamic manner so that it can be utilized across multiple industries and sectors to solve real-world business problems. 

In my opinion, Docker is actually pretty fantastic. It's simple to use, and it's lightweight, especially when run on the correct architecture, like using an alternative application like OrbStack. I love that it works with multiple operating systems as well. This is something that could actually scale to production, given enough time to:

- genuinely properly review all output
- get subject matter experts on the development team
- continue to review and revise the output
- translate it from a terminal and console application into a fully developed application front end as well

This would also serve to solve significant problems that industries like the public sector, private sector, and defense sector are facing right now when it comes to AI security and AI security implementation. Again, it would require an extreme amount of actual nuance, overview, reviews, and revisions to be ready to be used to test, evaluate, and audit these AI systems in a practical and more automated manner than currently exists today.

Docker was very easy and very simple to actually apply to install on my MacBook. 

I do like what I selected because it's valuable and it does scale. I believe that if I continue to work in this direction, I would genuinely be able to carve out a niche for myself and potentially turn this into a small business too, where I could turn a tidy sum, or align the business with my existing industry in order to generate revenue, or at least create opportunities for revenue generation for the college, and contribute back to the school that I love so much and the community that I am blessed enough to live in every single day. 

 in terms of using and learning Docker, I did have some previous familiarity with Docker because I've been quite the fanatic about cryptocurrency and blockchain technology. Oftentimes, interfacing with that technology would involve spinning up Docker containers, creating nodes, and interacting with networks of other nodes.

It was really more so just a bit of review in that aspect, understanding once more the intricacies of each line of code and how it contributes to the output and performance you get, and actually containerizing a C# application. The amount of code to write for the C# application was frankly insane, so I did have to use AI generation. I used Gemini Neon at medium weight for my AI output.

The entirety of the Docker file was written by myself. Each line and each CS file was reviewed for accuracy, appropriate commenting, and explicit commenting as well, to ensure that the results can be replicated and that this program can continue to be modified, refined, and updated (if I choose to actually pursue it as a potential application to supplement my existing needs in my work). 

 I did choose a Docker application because I value the aspects of immutability and packaging applications into.

In terms of any other prior background learning that I did, I did use Microsoft's tutorial on containerizing a Docker app. I did not run through the tutorial myself. Rather, I just hammered out the concepts from the Microsoft Learn website, as well as modified some of the commands so I could actually use them for my application (as well as ensure that I was getting the correct output as expected).

The final step really was just deleting the containers themselves. I wanted to make sure that I didn't actually leave these containers running on my PC, my Mac, at least not at this stage in time, so it was just deleting any previous containers.