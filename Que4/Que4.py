import requests
from bs4 import BeautifulSoup
import csv

url = "https://books.toscrape.com/catalogue/category/books/travel_2/index.html"
headers = {"User-Agent": "Mozilla/5.0"}

response = requests.get(url, headers=headers)
response.encoding = "utf-8"
soup = BeautifulSoup(response.text, "html.parser")

books = soup.find_all("article", class_="product_pod")

csv_file = "books_travel.csv"

with open(csv_file, "w", newline="", encoding="utf-8") as file:
    writer = csv.writer(file)
    writer.writerow(["Book Name", "Rating", "Price"])

    for book in books:
        name = book.h3.a["title"]
        rating = book.p["class"][1]
        price = book.find("p", class_="price_color").text.strip().replace("Â", "")
        writer.writerow([name, rating, price])

print("Data saved to books_travel.csv")

print("\nData read from CSV:\n")

with open(csv_file, "r", encoding="utf-8") as file:
    reader = csv.reader(file)
    for row in reader:
        print(row)