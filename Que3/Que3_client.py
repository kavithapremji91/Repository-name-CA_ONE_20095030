import socket

client = socket.socket(socket.AF_INET, socket.SOCK_STREAM)
client.connect(("localhost", 9999))

print("EasyDrive Registration")
print("----------------------")

name = input("Enter Name: ")
address = input("Enter Address: ")
pps = input("Enter PPS Number: ")
license_doc = input("Enter Driving License document: ")

data = f"{name}|{address}|{pps}|{license_doc}"
client.send(data.encode())

reg_number = client.recv(1024).decode()

print("\nRegistration successful.")
print("Your registration number is:", reg_number)

client.close()