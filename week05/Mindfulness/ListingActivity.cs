using System;
using System.Collections.Generic;

public class ListingActivity : Activity
{
    private int _count;
    private List<string> _prompts;

    public ListingActivity(string name, string description) : base(name, description)
    {
        _count = 0;
        _prompts = new List<string>();
    }

    public void Run()
    {
        
    }

    private string GetRandomPrompt()
    {
        return "";
    }

    private List<string> GetListFromUser()
    {
        return new List<string>();
    } 

}