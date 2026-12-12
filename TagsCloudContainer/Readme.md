Примеры команд:
1) Примерно равные количества слов
dotnet run --project TagsCloudContainer -- -i input_equal.txt -o cloud_1_equal.png -w 1000 -h 800 --painter random

2) Большая разница в количестве слов
dotnet run --project TagsCloudContainer -- -i input_dominant.txt -o cloud_2_dominant.png -w 1200 -h 1000 --painter gradient

3) Множество скучных слов
dotnet run --project TagsCloudContainer -- -i input_boring.txt -o cloud_3_boring.png -w 1000 -h 800 --painter random

4) Явное указание цвета
dotnet run --project TagsCloudContainer -- -i input_equal.txt -o cloud_4_red.png -w 1000 -h 800 --color Red

5) Расширение .docx
dotnet run --project TagsCloudContainer -- -i document.docx -o cloud_5_docx.png -w 1200 -h 800 --painter gradient

6) Другой шрифт
dotnet run --project TagsCloudContainer -- -i input_dominant.txt -o cloud_6_font.png -w 1200 -h 800 --font "Times New Roman" --painter gradient

7) Текст прозой .txt
dotnet run --project TagsCloudContainer -- -i story.txt -o cloud_7_prose_txt.png --painter random --format prose

8) Текст прозой .docx
dotnet run --project TagsCloudContainer -- -i story.docx -o cloud_8_prose_docx.png --painter gradient --format prose