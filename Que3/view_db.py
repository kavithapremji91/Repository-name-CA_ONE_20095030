import sqlite3

# connect to database
conn = sqlite3.connect("customers.db")
cursor = conn.cursor()

# fetch all data
cursor.execute("SELECT * FROM customers")
rows = cursor.fetchall()

# print data
print("\n--- Customer Records ---\n")

for row in rows:
    print("ID:", row[0])
    print("Name:", row[1])
    print("Address:", row[2])
    print("PPS:", row[3])
    print("License:", row[4])
    print("Reg Number:", row[5])
    print("-----------------------")

conn.close()