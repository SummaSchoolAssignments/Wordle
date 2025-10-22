using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Wordle.Data;
using System;
using System.Linq;

namespace Wordle.Models;

public static class WordleWords
{
    public static void Initialize(IServiceProvider serviceProvider)
    {
        using (var context = new WordleContext(
            serviceProvider.GetRequiredService<
                DbContextOptions<WordleContext>>()))
        {

            if (context.Words.Any())
            {
                return;
            }
            context.Words.AddRange(
               new Word
               {
                   Letters = "APPLE",
                   Length = 5,
                   Created = DateTime.Now.AddDays(-10),
                   TimesGuessed = 0
               },
                new Word
                {
                    Letters = "BREAD",
                    Length = 5,
                    Created = DateTime.Now.AddDays(-9),
                    TimesGuessed = 0
                },
                new Word
                {
                    Letters = "CLOUD",
                    Length = 5,
                    Created = DateTime.Now.AddDays(-8),
                    TimesGuessed = 0
                },
                new Word
                {
                    Letters = "DREAM",
                    Length = 5,
                    Created = DateTime.Now.AddDays(-7),
                    TimesGuessed = 0
                },
                new Word
                {
                    Letters = "EARTH",
                    Length = 5,
                    Created = DateTime.Now.AddDays(-6),
                    TimesGuessed = 0
                },
                new Word
                {
                    Letters = "FLAME",
                    Length = 5,
                    Created = DateTime.Now.AddDays(-5),
                    TimesGuessed = 0
                },
                new Word
                {
                    Letters = "GRACE",
                    Length = 5,
                    Created = DateTime.Now.AddDays(-4),
                    TimesGuessed = 0
                },
                new Word
                {
                    Letters = "HOUSE",
                    Length = 5,
                    Created = DateTime.Now.AddDays(-3),
                    TimesGuessed = 0
                },
                new Word
                {
                    Letters = "IMAGE",
                    Length = 5,
                    Created = DateTime.Now.AddDays(-2),
                    TimesGuessed = 0
                },
                new Word
                {
                    Letters = "JELLY",
                    Length = 5,
                    Created = DateTime.Now.AddDays(-1),
                    TimesGuessed = 0
                },
                new Word
                {
                    Letters = "KNIFE",
                    Length = 5,
                    Created = DateTime.Now,
                    TimesGuessed = 0
                }
            );
            context.SaveChanges();
        }
    }
}