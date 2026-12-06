using System;

class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video("Funny video", "John", 300);

        video1.AddComment(new Comment("Mara", "Love this"));
        video1.AddComment(new Comment("Emma", "great"));
        video1.AddComment(new Comment("Alex", "wow!"));

        Video video2 = new Video("cute pets", "Katie", 180);

        video2.AddComment(new Comment("Jane", "So cute!"));
        video2.AddComment(new Comment("Samantha", "cats are awesome"));
        video2.AddComment(new Comment("Anna", "My favorite video ever."));

        Video video3 = new Video("makeup tut", "Emily", 600);

        video3.AddComment(new Comment("Mia", "never thought of this"));
        video3.AddComment(new Comment("Bella", "wow gorgeous"));
        video3.AddComment(new Comment("Lily", "i need the lipgloss"));

        List<Video> videos = new List<Video>();

        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);

        foreach (Video video in videos)
        {
            video.DisplayVideo();
        }
    }
}