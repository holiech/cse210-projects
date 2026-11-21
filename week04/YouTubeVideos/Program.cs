using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        // Video 1
        Video video1 = new Video(
            "Learn C# in 10 Minutes",
            "Code Academy",
            600);

        video1.AddComment(new Comment("John", "Great tutorial!"));
        video1.AddComment(new Comment("Sarah", "Very helpful."));
        video1.AddComment(new Comment("Mike", "Thanks for sharing."));
        video1.AddComment(new Comment("Grace", "Easy to understand."));

        videos.Add(video1);

        // Video 2
        Video video2 = new Video(
            "Introduction to Programming",
            "Tech World",
            850);

        video2.AddComment(new Comment("Peter", "Awesome video!"));
        video2.AddComment(new Comment("Lisa", "I learned a lot."));
        video2.AddComment(new Comment("James", "Please make more."));
        video2.AddComment(new Comment("Mary", "Well explained."));

        videos.Add(video2);

        // Video 3
        Video video3 = new Video(
            "Object-Oriented Programming",
            "Programming Hub",
            720);

        video3.AddComment(new Comment("David", "Excellent content."));
        video3.AddComment(new Comment("Emma", "This helped my homework."));
        video3.AddComment(new Comment("Kevin", "Very clear examples."));
        video3.AddComment(new Comment("Anne", "Thank you!"));

        videos.Add(video3);

        // Video 4
        Video video4 = new Video(
            "BYU CSE 210 Tips",
            "Student Success",
            540);

        video4.AddComment(new Comment("Raila", "This is exactly what I needed."));
        video4.AddComment(new Comment("Brian", "Great explanation."));
        video4.AddComment(new Comment("Faith", "Helped me finish my assignment."));
        video4.AddComment(new Comment("Joseph", "Keep it up!"));

        videos.Add(video4);

        // Display Videos
        foreach (Video video in videos)
        {
            Console.WriteLine("--------------------------------");
            Console.WriteLine($"Title: {video.GetTitle()}");
            Console.WriteLine($"Author: {video.GetAuthor()}");
            Console.WriteLine($"Length: {video.GetLength()} seconds");
            Console.WriteLine($"Comments: {video.GetCommentCount()}");
            Console.WriteLine();

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine(
                    $"{comment.GetCommenterName()}: {comment.GetCommentText()}");
            }

            Console.WriteLine();
        }
    }
}