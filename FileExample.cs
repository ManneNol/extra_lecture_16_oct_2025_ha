namespace App;

class FileExample
{
    static void Run()
    {
        bool file_was_found = File.Exists("words.txt");
        
        if(file_was_found)
        {
            string[] words = File.ReadAllLines("words.txt");
            
            for(int i = 0; i < words.Length; ++i)
            {
                Console.WriteLine(words[i]);
            }
        }
        
        string[] words_to_save = {"these", "are", "some", "lines", "in", "a", "file"};
        
        File.WriteAllLines("words.txt", words_to_save);
    }
}
