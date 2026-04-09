import socket
import sqlite3
import random

conn = sqlite3.connect("customers.db")
cursor = conn.cursor()

cursor.execute("""
CREATE TABLE IF NOT EXISTS customers (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    name TEXT,
    address TEXT,
    pps TEXT,
    license TEXT,
    reg_number TEXT
)
""")
conn.commit()

server = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
server.bind(("localhost", 9999))
server.listen(5)

print("Server is running on localhost:9999 ...")

while True:
    client, addr = server.accept()
    print("Connected to client:", addr)

    data = client.recv(1024).decode()
    name, address, pps, license_doc = data.split("|")

    reg_number = "REG" + str(random.randint(1000, 9999))

    cursor.execute(
        "INSERT INTO customers (name, address, pps, license, reg_number) VALUES (?, ?, ?, ?, ?)",
        (name, address, pps, license_doc, reg_number)
    )
    conn.commit()

    client.send(reg_number.encode())
    client.close()