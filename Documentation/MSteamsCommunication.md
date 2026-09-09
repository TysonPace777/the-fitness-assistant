Michael Allred

7/6 12:36 PM

Team Channel

Hey

Project

10

,

This chat is a private channel just for your use. Please remember to use it as your main means of communication to help with grading and for me to know who needs help.

I’m praying for your success and I look forward to seeing what you guys make!

-Brother Allred

Holly Anne Briggs

7/6 4:35 PM

here's my github and my email.

Hi everyone! Looking forward to working with you all.

Maybe this is a good time for everyone to share their strengths and what parts of the project they're most interested in. Also, knowing what you want to avoid doing is also as useful as knowing want you to do. That might make it easier to divide up the work fairly.

For anyone who wants it, here's my GitHub profile:
https://github.com/Hollypie

GitHub username: Hollypie
Email: hollybriggs1701e@gmail.com

Some areas I've worked with recently that might be useful for this project:

Backend development. I'm comfortable with C# and ASP.NET and enjoy backend work.

Databases. I've built databases with SQLite and PostgreSQL, including creating seeding scripts. Since this will be a hosted production project, I'd lean toward PostgreSQL, but I've also worked with MongoDB and am happy to use that if the team thinks it's the better fit.

Hosting. I've deployed projects on Render. One limitation of the free tier is that only one person gets access to the production terminal, so if we use Render we'll probably want to think about who manages deployment. I'm also happy to learn another hosting platform if we decide to use something else.

Authentication & APIs. I'm currently building a Blazor app for my husband's small business where I've implemented Google OAuth, Google Calendar integration, and a visual calendar interface.

Application development. I've built CRUD applications, filtering and search features, forms, validation, error handling, and calculation logic. I'd say I'm comfortable with those, although validation and error handling are areas I'm still improving.

UI/Design. Before going back to school I worked as a graphic designer at a large tech company for about five years, so I'm also happy working on CSS, layouts, and interface design.

One idea for organizing the work is to divide responsibilities into larger feature areas so we're mostly working in different parts of the codebase. That could reduce merge conflicts and make it easier for everyone to work independently. For example:

Database design, data models, seeding, deployment, and documentation

Authentication, authorization, middleware, and user accounts

Nutrition/exercise calculators and business logic

Food tracking, CRUD operations, forms, validation, and filtering

Dashboard, reporting, and progress metrics

Frontend, CSS, layouts, and overall UI

Testing, bug fixing, and polishing

Creating a maintaining a Trello board

I'm happy to work in any of those areas.

What does everyone else enjoy working on, or what are you hoping to get more experience with? If we know everyone's strengths and interests, I think it'll be easier to divide things up in a way that feels fair.

👍

1 Like reaction.

Pastor Zimondi

7/6 11:55 PM

Here is my github username pzimondi and my email is zimondimunashe@gmail.com

👍

1 Like reaction.

Tyson James Pace

7/7 12:37 PM

Repository

I have created the repository and added Holly and Pastor Zimondi. Just need Jaime too. Once you get in, clone it to your computer and add your own quote so we can submit it once everyone's quote is on there.

Jaime Santiago Herrera David

7/8 6:50 PM

Hi Tyson, Here's my user santiagohrd, email santiagohrd1@gmail.com

👍

1 Like reaction.

Tyson James Pace

7/8 9:24 PM

Got it. You're added

Pastor Zimondi

7/9 11:10 AM

Meeting

Hello everyone! By the way what time is out team meeting?

Tyson James Pace

7/9 11:16 AM

It should be in a little under 2 hours but I don’t know if we meet this week.

Pastor Zimondi

7/9 11:16 AM

Okay, if we can't, we can always meet next week.

Tyson James Pace

7/9 12:19 PM

Meet in 40 minutes

It looks like this week's assignment counts for everyone when you submit it as well. Lets meet at the specified time in 40 minutes to get that done. We just need everyone to contribute a quote to the repository and then meet to work on the project plan. In canvas is shows submissions count for everyone so we should work on it together.

Tyson James Pace

7/9 12:19 PM

Project plan

Thursday, July 9, 2026 1:00 PM

Join

Scheduled a meeting

Tyson James Pace

7/9 1:21 PM

This is what the quote looks like. Just add on to the bottom so we can submit before Saturday

Pastor Zimondi

7/9 1:22 PM

Okay, I will.

Pastor Zimondi

7/10 2:57 AM

I added my quote

Holly Anne Briggs

7/10 11:17 AM

I submitted the Git repo setup assignment for everybody.

I think submitting this assignment basically submitted it for everybody.

Tyson James Pace

7/10 11:20 AM

It’s submitted for me. Thank you

Holly Anne Briggs

7/11 5:30 PM

Please pull from main before continuing work.

Hey guys,

While setting up the database context and connecting PostgreSQL for my development environment, I noticed that some generated files had already been committed to the GitHub main branch. These included files like bin and obj folders.

These files are created automatically by .NET when we build the project, and they are specific to each person's development environment. They don't need to be shared through Git, and having them tracked can cause unnecessary merge conflicts when multiple people are working on different branches.

I added a .gitignore file to tell Git to ignore these generated files going forward, and I merged that cleanup into main so everyone can start from the same clean project setup.

Before continuing your work or merging your branches, please pull the latest changes from main so you have the updated .gitignore and project cleanup.

Thanks!

Holly Anne Briggs

7/11 5:41 PM

These are the tables in the database that I have created.

So I needed to anticipate the kind of data you would need for these calculators and food diary features. These are preliminary. I can absolutely change them but I thought having a database ready to work with and in would benefit your work. I created four tables. If you want any changes let me know. I'll just put the models here:

public class User

{

    public int UserId { get; set; }



    public string Email { get; set; } = "";



    public string DisplayName { get; set; } = "";



    public double Height { get; set; }



    public double Weight { get; set; }



    public int Age { get; set; }



    public ICollection<FoodLogEntry> FoodLogEntries { get; set; } = new List<FoodLogEntry>();



    public ICollection<Food> Foods { get; set; } = new List<Food>();



    public ICollection<CalorieGoal> CalorieGoals { get; set; } = new List<CalorieGoal>();

}

public class Food

{

    public int FoodId { get; set; }



    public string Name { get; set; } = "";



    public int Calories { get; set; }



    public string ServingSize { get; set; } = "";



    public int? CreatedByUserId { get; set; }



    public User? CreatedByUser { get; set; }



    public ICollection<FoodLogEntry> FoodLogEntries { get; set; } = new List<FoodLogEntry>();

}

public class CalorieGoal

{

    public int CalorieGoalId { get; set; }



    public int UserId { get; set; }



    public User User { get; set; } = null!;



    public string GoalType { get; set; } = "";



    public int DailyCalories { get; set; }

}

public class FoodLogEntry

{

    public int FoodLogEntryId { get; set; }



    public int UserId { get; set; }



    public User User { get; set; } = null!;



    public int FoodId { get; set; }



    public Food Food { get; set; } = null!;



    public DateTime LogDate { get; set; }



    public string MealType { get; set; } = "";



    public double Servings { get; set; }

}

This model builder code explains the tables relationships to each other. like "one to many" and stuff like that.

        modelBuilder.Entity<FoodLogEntry>()

            .HasOne(f => f.User)

            .WithMany(u => u.FoodLogEntries)

            .HasForeignKey(f => f.UserId)

            .OnDelete(DeleteBehavior.Cascade);



        // Food -> FoodLogEntries

        modelBuilder.Entity<FoodLogEntry>()

            .HasOne(f => f.Food)

            .WithMany(food => food.FoodLogEntries)

            .HasForeignKey(f => f.FoodId)

            .OnDelete(DeleteBehavior.Cascade);



        // User -> Created Foods

        modelBuilder.Entity<Food>()

            .HasOne(f => f.CreatedByUser)

            .WithMany(u => u.Foods)

            .HasForeignKey(f => f.CreatedByUserId)

            .OnDelete(DeleteBehavior.SetNull);



        // User -> CalorieGoals

        modelBuilder.Entity<CalorieGoal>()

            .HasOne(c => c.User)

            .WithMany(u => u.CalorieGoals)

            .HasForeignKey(c => c.UserId)

            .OnDelete(DeleteBehavior.Cascade);

    }

Holly Anne Briggs

7/14 4:33 PM

I merged my branch with Main, so please pull from main and test it.

I saw no conflicts with the main branch and the features I added appear to be working and complete so I figured this would be a good point to merge with main and have you guys test it with the above instructions before moving on.

Let me know if you guys are having any challenges and I will try to help.

Tyson James Pace

7/13 1:32 PM

Sprint Plan

I have started the sprint plan for this week. Here is the document for us to use:

W03-sprint1-record.docx - Google Docs

CSE 499 Sprint Record Week This record is for (Put and X on one): _X_ W03 Sprint 1 • **_ W04 Sprint 2 • _** W05 Sprint 3 • \_\_ W06 Sprint 4 Accountability Record Record each team member...

docs.google.com

Holly Anne Briggs

7/14 4:33 PM

thanks, this is great

Holly Anne Briggs

7/14 4:28 PM

I've made a lot of progress. I made some instructions to help you.

Hi guys,

I've been working steadily this week. I figure your jobs get a lot easier if there is a database in existence when you are creating your crud operations. So I have google Oauth working. It should direct you to register or login. And the app is set up to recognize a new user. If you are a new user it automatically creates a user entry in the Users table in the database and then the app detects if the user has any content in the food portion of the database, it will automatically seed the database with some data. The purpose for the data seeding is so that testers/graders will have something to see right away when we demo this project. Also you will have something to work with when you are creating the calculators and crud operations to edit and manage this data.

Getting this to work for you will take some setup. Here are some instructions. I also added the setup instructions in the README file in the project.

# 🏋️ The Fitness Assistant - Local Development Setup

## Updating Your Local Project

After changes are merged into `main`, update your local repository:

```bash

git checkout main

git pull

```

If you are working on a feature branch:

```bash

git checkout your-feature-branch

git merge main

```

---

# 1. Install Required Tools

Make sure you have:

- .NET 9 SDK

- PostgreSQL

- Visual Studio Code (recommended)

Verify your .NET installation:

```bash

dotnet --version

```

---

# 2. Create Your Local PostgreSQL Database

Each developer needs their own local database.

Open PostgreSQL (psql or pgAdmin) and create:

```sql

CREATE DATABASE fitnessassistant;

```

Your database name should match your connection string.

---

# 3. Configure Your Local Connection String

Create or update:

```

appsettings.Development.json

```

Add your local PostgreSQL connection:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=fitnessassistant;Username=postgres;Password=YOUR_PASSWORD"
  }
}
```

Replace:

```

YOUR_PASSWORD

```

with your local PostgreSQL password.

---

# 4. Apply Entity Framework Migrations

From the project folder (the folder containing the `.csproj` file), run:

```bash

dotnet ef database update

```

This creates all required tables:

- Users

- Foods

- FoodLogEntries

- CalorieGoals

If Entity Framework tools are not installed:

```bash

dotnet tool install --global dotnet-ef

```

Then run:

```bash

dotnet ef database update

```

---

# 5. Configure Google Login (For Authentication Testing)

These are the Google OAuth credentials for this project.

Client Id = removed

Client Secret = removed

Google OAuth credentials are stored locally using .NET User Secrets. Not in the .env file like in React and Node.js projects. I have these credentials saved in an .env file which is ignored by github via the .gitignore file, but this is not the usual practice in Blazor projects usually.

Initialize user secrets:

```bash

dotnet user-secrets init

```

Add your Google OAuth credentials:

```bash

dotnet user-secrets set "Authentication:Google:ClientId"



dotnet user-secrets set "Authentication:Google:ClientSecret"

```

Your local Google OAuth redirect URI must be:

```

```

---

# 6. Run the Application

Always run the application using HTTPS:

```bash

dotnet watch --launch-profile https

```

Open:

```

```

For Google authentication testing, do **not** use:

```bash

dotnet watch

```

because it runs the app using HTTP and will cause:

```

Error 400: redirect_uri_mismatch

```

---

# 7. Testing Authentication

1. Click **Login with Google**

2. Complete Google authentication

3. After successful login:
   - A login cookie is created

   - The application checks the `Users` table

   - A user record is automatically created if one does not already exist

To verify:

```sql

SELECT * FROM "Users";

```

---

# Database Troubleshooting

## Tables Are Missing

Run:

```bash

dotnet ef database update

```

---

## Need a Fresh Local Database

Drop your local database:

```sql

DROP DATABASE fitnessassistant;

```

Create it again:

```sql

CREATE DATABASE fitnessassistant;

```

Then apply migrations:

```bash

dotnet ef database update

```

---

# Production Notes

Local development:

- Local PostgreSQL database

- Local User Secrets

- HTTPS launch profile

Render production:

- Render PostgreSQL database

- Environment variables for secrets

- Production Google OAuth redirect URI

Local secrets are never committed to GitHub and are not used by Render.

Tyson James Pace

7/15 12:49 PM

I was able to get my local dev set up. Thanks

Holly Anne Briggs

7/15 4:49 PM

excellent

Holly Anne Briggs

7/16 12:59 PM

Meeting in "Project 10 Team Private Channel" ended

Holly Anne Briggs

7/16 1:01 PM

anyone coming to the meeting?

Pastor Zimondi

7/16 10:11 PM

Hello everyone. I'm sorry I have been very busy with work. My working time changed. I will be at work the time I'm supposed to attend meetings. Are there specific tasks I need to do, so that i can work on them?

Tyson James Pace

7/17 1:54 PM

Sorry about that. Check the sprint tracker document I shared for some tasks that aren’t claimed or just work on the home page a bit

Pastor Zimondi

7/18 12:27 AM

Okay, thanks. I will do so.

Holly Anne Briggs

7/18 3:42 PM

Our Project is hosted to Render. Everyone will want to pull from main again.

I did some work to get our project hosted to render. I had some issues with migration and database seeding but I believe it's working well now. Those issues shouldn't be a problem going forward but please try to logon and if you have any problems please let me know. I'd be very interested in the errors codes you see and maybe send me a screenshot if you have issues.

Our project link is: https://the-fitness-assistant.onrender.com/

Also, I had to make some changes in Main. Because the hosted site literally works directly from the main branch when I was troubleshooting I had no choice but to make direct commits to the main branch. I'm working in authentication again so I will be working in my own branch again for now.

Holly Anne Briggs

7/18 6:36 PM

A note about authentication

So I've been working on protecting the individual pages with authentication. It's behavior may be confusing to you. When you click to log out it will log out but if you click on the calculator or tracker in the navigation it automatically logs you back in. If you want to test it you can go to the protected pages url directly in an incognito window and it will prompt you to login. Logout is working. It's just how Oauth and Blazor apps work. The application correctly deletes its own authentication cookie. Because Google OAuth uses single sign-on, if the browser still has an active Google session, the next authentication challenge silently signs the user back into the application. Testing in an incognito window or after signing out of Google confirms that page authorization works correctly. I'll have to explain this in our demo video so the testers understand.

Holly Anne Briggs

7/18 6:46 PM

Please pull from main

I've hit some great milestones with the authentication and the render site. I'm committed all the changes and merged into main. If you are starting another feature it's a good time to pull from main before starting a new branch.

Tyson James Pace

7/19 7:49 PM

Development server issues.

Holly

Anne

Briggs

I can't get logged in on the development server because it needs a google client ID and Secret which I don't have in my appsettings.development.json. It just says "access blocked: authentication error" and that the oauth client was not found. Can you share the client id and secret for me to be able to log into the development site or help me get in some other way to continue working on the project?

Holly Anne Briggs

7/20 9:22 PM

These are the instructions from our README.md that pertain to setting those into the saved secrets in .NET. # 5. Configure Google Login (For Authentication Testing)

Google OAuth credentials are stored locally using .NET User Secrets.

Initialize user secrets:

```bash

dotnet user-secrets init

```

Add your Google OAuth credentials:

```bash

dotnet user-secrets set "Authentication:Google:ClientId" ""



dotnet user-secrets set "Authentication:Google:ClientSecret" "

```

Your local Google OAuth redirect URI must be:

```

```

---

Tyson James Pace

7/20 9:23 PM

Ok thanks, I’ll give it a try in a minute when I can sit down to do a little work

Holly Anne Briggs

7/20 11:39 PM

dotnet user-secrets set "Authentication:Google:ClientId" " removed"Authentication:Google:ClientSecret" "removed are the two commands you need to do in the terminal after running dotnet user-secrets init I hope this makes sense

Tyson James Pace

7/21 9:39 AM

Sprint Plan this week

Here is the link to the document:

week4-sprint2-record.docx - Google Docs

Please fill in your name and tasks to work on

week4-sprint2-record.docx - Google Docs

CSE 499 Sprint Record Week This record is for (Put and X on one): ** W03 Sprint 1 • \_X** W04 Sprint 2 • **\_ W05 Sprint 3 • ** W06 Sprint 4 Accountability Record Record each team member...

docs.google.com

Holly Anne Briggs

7/21 11:23 PM

Thanks for this. I hope you got access using the client ID and client Secret.

Holly Anne Briggs

7/22 8:21 PM

Pull from main

I created a branch for my backup database project. Once I completed it I merged it with main. So the database for our app is being backed up daily and is stored on my headless server which is a raspberry pi. It's super cool. It's been a ton of work and research and learning. I've had to learn how to create a desktop computer and remotely access over a local network, I can work in it with a monitor or using remote screen share or accessing it using ssh and running it through command line. I've been using the commandline ssh method the most and it's really helping me to learn linux.

what this backup does is it runs a script that creates a backup sql file, then stores it in a file directory for backups with the addition of a timestamp. There is a script that detects if there is a backup older than 30 days and deletes it, so that the backups only maintain a months worth of data, then there is a linus corn line that I configured in my linux OS that runs that file every day at 2am.

It's a neat little thing to add to the project. I can briefly mention it in the demo video when we submit it for grading.

The only thing that changed the repo was that I added two files to the project folder that are documentation files that explain and describe how the backup database works and how to restore a database once it's been either corrupted or destroyed.

Looking forward to meeting tomorrow. I hope everyone is doing well.

👍

1 Like reaction.

Holly Anne Briggs

7/22 9:06 PM

My updated .env file

Now traditionally, Blazor projects aren't supposed to save environment variables in an .env file like other MVC architecture types. I however found it extremely useful to store these variables and passwords in an .env file that is ignored by git via the .gitignore file. In case you want to see the environment variables and configurations for the separate databases I'm posting it's contents below. It might not be a bad idea for you to create a .env file in the project root folder and copy these below in it in case you need the client ID, client secrets, postgres render urls, etc.

Client Id = removed

Client Secret = removed

# Render database Connections info

Hostname = removed

Port = 5432

Database = the_fitness_assistant

Username = the_fitness_assistant_user

Password = removed

Internal Database URL = removed

External Database URL = removed

PSQL removed the_fitness_assistant_user the_fitness_assistant

# raspberry pi postgres pg_dump connecting script, This script connects the pi to the render database

/usr/lib/postgresql/18/bin/pg_dump \

--no-owner \

-h removed .oregon-postgres.render.com \

-U the_fitness_assistant_user \

-d the_fitness_assistant \

-f ~/db_backups/test_pgpass_backup.sql

# this is the code I ran to create a user in the fitness database and the password I created. This is on the raspberry pi.

# postgres=# CREATE USER fitness WITH PASSWORD 'removed';

Holly Anne Briggs

7/23 12:59 PM

Meeting in "Project 10 Team Private Channel" ended

Tyson James Pace

7/23 1:24 PM

Team Members

Jaime

Santiago

Herrera

David

,

Pastor

Zimondi

Just wondering how things are going with you guys. We have extra tasks in the project and would love your help if you're available. Let us know where you're at with doing your part in the project.

Tyson James Pace

7/24 12:45 PM

Sprint Standup

I forgot to mark my attendance so I just resubmitted the standup doc. That's why it might say turned in late.

Holly Anne Briggs

7/24 7:31 PM

no problem

Holly Anne Briggs

7/24 7:36 PM

Pull from main again. I created another feature, genereate PDF

I created a generate and download pdf feature that is a button on the dashboard. It doesn't have styling yet so it's not pretty. But it does work. at least it does for me. I had to merge with main in order to test in the render to see if it works.

Because this feature is supposed to send a command to the browser a portion of it had to be in Javascript. The package reference has been added to the .csproj file so the QuestPDF package should automatically install. if the button doesn't work for you I'd check that you have that feature installed but I think it's supposed to do that automatically when you build it from the main branch the first time you run the dotnet watch command.

Holly Anne Briggs

7/24 7:55 PM

New feature I'm working on

I've been playing with my raspberry pi again and had an idea to incorporate it into this fitness project. I can't guarantee I can pull this off but if I do I think it'll be cool I have this breadboard with some circuitry components like led's and resistors. The raspberry pi has GPIO pins connected to the processor that are programable. It uses a python library called RPi.GPIO. I basically create three circuits wired to three specific GPIO pins and I use python commands to turn the pins on or off, like True and False or binary 1 and 0.

The plan is this. I want to create a feature where the user can create daily tasks/goals. And they can be anything, like get a 10,000 steps in a day or workout at the gym or eat a salad or protein shake. I figure I can put these goals in a div as part of the dashboard and allow the user to check them off as the complete them.

What the led's do is they indicate the daily goal status. Each task or goal will have a Boolean value whether or not it's been completed that day. I want to run a python program to the pi that checks the present status of the daily tasks list. If none of the tasks have been completed I want it do display the red led, if some of the tasks have been completed, I want the yellow led to display and finally if all of the daily tasks have been completed I want the green led to display.

I absolutely know how to write the python code to control the leds but I'm not sure yet how to get the python code to access the render database for the tasks list status. I imagine it will be using some postgres connect code and some sql queries.

Holly Anne Briggs

7/24 9:46 PM

fyi - I haven't been deleting branches even after merging.

I know I haven't been deleting branches after merging. Because I like to be able to start over with a much earlier commit sha if things get messy and have catastrophic failure. I can see snapshots of previous states based on features if I keep the branches rather than deleting them. My tendency to tinker and break things kinda makes this a good idea.

Holly Anne Briggs

7/27 3:04 PM

I finished another large feature. I merged with main. Please pull from main

I added the daily tasks feature, Including a tasks progress status indicator on the dashboard. I made some subtle changes to the Navbar and it's styling. Feel free to change it if you like. I added styling to the dashboard and to the tasks page. My goal was to mimic what you already had going. I'm not super knowledgeable with css, so if you want to change anything I've done with the styling. Feel completely at liberty to change it.

I'm gonna need to fix migration stuff so that EF Core doesn't conflict with the new tables added to the database context when deploying to render. Expect frequent commits to main while I fix that. There is no way to troubleshoot that from a branch.

I also have been working on the hardware portion of the tasks status indicator. It's been super fun. I'll be happy to demonstrate it on Thursday. Once I get these new tasks and completedtasks tables working in render. Other than polishing up. like adding more documentation or error handling or form validation, after those things I think I'm done. I don't have any other features to add.

I got this working in Render. You'll need to add your own tasks to test it. I decided against changing the seeder service to include the tasks.

Holly Anne Briggs

7/24 10:55 PM

I created another small feature and merged with main again so remember to pull from main

I got another idea and it was so simple and easy and so appropriate to the spirit of this application that I just had to do it.

I created a small feature that displays a random inspirational fitness related quote to the home page every time the page refreshes.

I know the two things on the screen look super ugly now. I'm not added styles to them yet. It's because I want to add a daily tasks/goals feature and that will also be part of the display and I want to incorporate that into the styling or design before spending time styling these when I'll just have to change it again after that feature gets added.

Pastor Zimondi

7/25 10:02 AM

I did my part and created a pull request. You can merge it once you go through it.

Holly Anne Briggs

7/27 3:25 PM

Looked good to me. I merged your pull request into main.

Tyson James Pace

7/28 10:26 AM

This week's sprint plan

Here is the link for this week's sprint plan:

week5-sprint3-record.docx - Google Docs

week5-sprint3-record.docx - Google Docs

CSE 499 Sprint Record Week This record is for (Put and X on one): ** W03 Sprint 1 • \_** W04 Sprint 2 • **X\_ W05 Sprint 3 • ** W06 Sprint 4 Accountability Record Record each team member...

docs.google.com

Holly Anne Briggs

7/28 9:26 PM

Thanks for this. I added to it.

Holly Anne Briggs

7/30 10:27 AM

summary of my Standup meeting contribution - sprint 3

This week I focused primarily on infrastructure and application improvements. I implemented authorization to protect authenticated pages and created a user dashboard displaying account information. I also built a database seeder service to populate both the development and production databases with sample data for demonstrations and testing. Outside of the application itself, I set up a Raspberry Pi as a remote Linux server and created an automated PostgreSQL backup system that securely backs up our Render database over SSH, removes backups older than 30 days, and runs automatically each night using cron. Most of my time this sprint was spent learning and configuring the supporting technologies—including Linux, PostgreSQL administration, SSH, and backup automation—to improve the reliability of our project.

Tyson James Pace

7/30 10:54 AM

My summary:

This week I have worked on the tracker page and functionality. The tracker page can now cycle through days and display the database’s stored foods for each meal that day, and can also add food to the desired meal or remove it, but only from the currently added foods in the db. Add food form will be implemented soon. More styling will be focused on in the next week.

Holly Anne Briggs

7/30 10:09 AM

I'm gonna miss our meeting today

Tyson,

I'm sorry I'm gonna have to miss todays standup meeting at one. I had stuff come up and I need to be in salt lake city today and wont be near my computer.

If we could reschedule for this evening. After 4 sometime, that would be great. I don't think we have much to cover. If not, that's fine. I can post everything I would have talked about at the meeting had I been there. I've already added most of my stuff to the sprint plan.

I'm not having any issues with the project. I've made good progress. Just wrapping up and polishing.

Thanks so much,

Holly

Holly Anne Briggs

7/30 10:12 AM

Perfect

Holly Anne Briggs

7/30 10:29 AM

I added my sprint summary to the sprint plan document. When you have entered your stuff, go ahead and submit it.

👍

1 Like reaction.

Tyson James Pace

7/30 10:54 AM

The standup is now submitted

👍

1 Like reaction.

Tyson James Pace

8/4 10:32 AM

Sprint plan for this week

Here is the link: week6-sprint4-record.docx - Google Docs

week6-sprint4-record.docx - Google Docs

CSE 499 Sprint Record Week This record is for (Put and X on one): ** W03 Sprint 1 • \_** W04 Sprint 2 • _\_\_ W05 Sprint 3 • \_X_ W06 Sprint 4 Accountability Record Record each team member...

docs.google.com

Holly Anne Briggs

8/4 8:55 PM

thanks so much for this

Holly Anne Briggs

8/4 9:17 PM

My mini sprint 4 update

Yesterday morning I got the final leg of my IoT portion of the project done. It is working. I'm thrilled. The concept is super simple but really fun. I got my raspberry pi LED circuits to respond to checking the tasks off. It responds in the same was the digital version on the dashboard works. It's satisfying to see it work. Looking forward to showing it in our next standup meeting. I'll be adding some validation to my daily tasks forms and I still need to add some error handling to the authentication routes

Holly Anne Briggs

8/6 1:00 PM

Meeting in "Project 10 Team Private Channel" ended

Holly Anne Briggs

8/10 1:03 PM

Meeting in "Project 10 Team Private Channel" ended

Tyson James Pace

8/10 1:07 PM

https://docs.google.com/document/d/1X14zgSh59s_7T9Pyci9BqUdqm8tCqC-r/edit

project-submission-worksheet.docx - Google Docs

CSE 499 Project Submission Worksheet Overview Complete this worksheet and submit it as your project submission. This is a group assignment, only one person will submit the worksheet. Project Proj...

docs.google.com

Holly Anne Briggs

8/10 1:53 PM

linked in

www.linkedin.com/in/holly-kinser-briggs-2aa360237

Holly Kinser Briggs - Novell | LinkedIn

As a Software Engineering student with a 4.0 GPA at BYU-Idaho, I am passionate about… · Experience: Novell · Education: Utah Valley University · Location: Orem · 9 connections on LinkedIn. View Hol...

www.linkedin.com

Last read

Michael Allred

8/15 9:15 PM

New

Great Work

Hey

Project

10

!

I just finished my final review of your project. I loved how it turned out. And so cool that you actually got the LED task status indicator working, I wasn't sure how that was going to look and I think it's great. The UI is clean and works well and I am a fan of fitness and health, so something like this is up my alley. Honestly, it's just a great amount of good work done for a small team.

My best to you and I pray for your future success,

-Brother Allred
