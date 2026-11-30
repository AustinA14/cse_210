using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();
        Video video1 = new Video();
        video1.SetTitle("How to not drown");
        video1.SetAuthor("Johnny Boy");
        video1.SetLength(320);
        video1.MakeComment("Joe", "Brilliant");
        video1.MakeComment("Mary", "I like.");
        video1.MakeComment("Juan", "Me gusta tu video");
        videos.Add(video1);

        Video video2 = new Video();
        video2.SetTitle("Why wrestling is manly");
        video2.SetAuthor("Juancina");
        video2.SetLength(230);
        video2.MakeComment("Chris", "Too good");
        video2.MakeComment("Josephina", "Lorem ipsum");
        video2.MakeComment("Alex", "I like roblox");
        videos.Add(video2);

        Video video3 = new Video();
        video3.SetTitle("The side effects of donuts");
        video3.SetAuthor("Anti obesity");
        video3.SetLength(46);
        video3.MakeComment("Chump", "I'm not fat");
        video3.MakeComment("Dunkin", "I disagree");
        video3.MakeComment("#1 obesity fan", "Best video yet my dude.");
        videos.Add(video3);

        foreach(Video video in videos)
        {
            video.DisplayVideo();
            video.DisplayComments();
        }
    }
}