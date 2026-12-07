Примеры команд:
1) Примерно равные количества слов
dotnet run -- -i input_equal.txt -o cloud_1_equal.png -w 1000 -h 800 --painter random

2) Большая разница в количестве слов
dotnet run -- -i input_dominant.txt -o cloud_2_dominant.png -w 1200 -h 1000 --painter gradient

3) Множество скучных слов
dotnet run -- -i input_boring.txt -o cloud_3_boring.png -w 1000 -h 800 --painter random

4) Явное указание цвета
dotnet run -- -i input_equal.txt -o cloud_4_red.png -w 1000 -h 800 --color Red

5) Расширение .docx
dotnet run -- -i document.docx -o cloud_5_docx.png -w 1200 -h 800 --painter gradient

6) Другой шрифт
dotnet run -- -i input_dominant.txt -o cloud_6_font.png -w 1200 -h 800 --font "Times New Roman" --painter gradient