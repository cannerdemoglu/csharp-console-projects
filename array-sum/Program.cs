// Array Sum

Console.WriteLine(DiziTopla(new[] { 3, 5, 2 }));

int DiziTopla(int[] sayilar)
{
    int toplam = 0;

    for (int i = 0; i < sayilar.Length; i++)
    {
        toplam += sayilar[i];
    }

    return toplam;
}