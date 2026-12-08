using System;
using System.Collections.Generic;
using System.IO;
public class Program
{
    private static int _lineIndex;
    private static int _depth;
    private static string[] _lines = null!;
    private static string _result = "";
    private static List<bool> _lastBranches = new List<bool>();
    static void Main()
    {
        string[] lines = File.ReadAllLines("tree.txt");
        Console.Write(BuildTree(lines));
        Console.ReadLine();
    }
    public static string BuildTree(string[] lines)
    {
        if (lines == null || lines.Length == 0)
        {
            throw new ArgumentException("Файл пустой.");
        }
        _lines = lines;
        _lineIndex = 1;
        _depth = 0;
        _result = "";
        _lastBranches.Clear();
        _result += _lines[0].Trim() + Environment.NewLine;
        PrintTree();
        return _result;
    }
    private static void PrintTree()
    {
        while (_lineIndex < _lines.Length)
        {
            string line = _lines[_lineIndex].Trim();
            if (line == "")
            {
                _lineIndex++;
                continue;
            }
            if (line == "END")
            {
                _lineIndex++;
                return;
            }
            if (line.StartsWith("BEGIN "))
            {
                string name = line.Substring(6);
                bool isLast = IsLastDirectory(_lineIndex);
                _result += GetIndent();
                if (isLast)
                {
                    _result += "└─" + name + Environment.NewLine;
                }
                else
                {
                    _result += "├─" + name + Environment.NewLine;
                }
                _lastBranches.Add(isLast);
                _depth++;
                _lineIndex++;
                PrintTree();
                _depth--;
                _lastBranches.RemoveAt(_lastBranches.Count - 1);
            }
            else
            {
                _lineIndex++;
            }
        }
    }
    private static bool IsLastDirectory(int index)
    {
        int depth = 1;
        for (int i = index + 1; i < _lines.Length; i++)
        {
            string line = _lines[i].Trim();
            if (line.StartsWith("BEGIN "))
            {
                depth++;
            }
            if (line == "END")
            {
                depth--;
                if (depth == 0)
                {
                    i++;
                    while (i < _lines.Length && _lines[i].Trim() == "")
                    {
                        i++;
                    }
                    return i >= _lines.Length || _lines[i].Trim() == "END";
                }
            }
        }
        return true;
    }
    private static string GetIndent()
    {
        string indent = "";
        for (int i = 0; i < _depth; i++)
        {
            if (_lastBranches[i])
            {
                indent += "  ";
            }
            else
            {
                indent += "│ ";
            }
        }
        return indent;
    }
}