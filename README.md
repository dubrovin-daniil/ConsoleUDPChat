<h1 align="center">WinForm/Console UDP Chat 💬</h1>

<p align="center">
  <img src="https://img.shields.io/badge/Language-C%23-blue.svg" alt="C#">
  <img src="https://img.shields.io/badge/Framework-.NET%20Windows%20Forms-green.svg" alt=".NET WinForms">
  <img src="https://img.shields.io/badge/Protocol-UDP-orange.svg" alt="UDP">
</p>

<p align="center">
  <b>A lightweight, peer-to-peer chat application built with C# and UDP sockets.</b><br>
  Allows real-time communication over a local network.
</p>

---

## 🚀 Key Features

* **P2P Communication:** Direct messaging without a centralized server.
* **Session-based History:** Manage multiple conversations simultaneously via the chat list.
* **UI Customization:** Choose between different text colors (Blue, Red, Yellow) for your messages.
* **Asynchronous Listening:** Uses background tasks to listen for incoming data without freezing the UI.

---

## 📖 How to Use

### 1. Initialize Local Port
Enter your desired port in the **"Local Port"** field and click the initialization button. This binds the application to listen for incoming packets.

### 2. Connect to a Peer
Enter the **Remote IP Address** and the **Remote Port** (the port your friend is listening on), then click **Connect**.

### 3. Start Chatting
* Set your **Username**.
* Select your preferred **Message Color**.
* Type your message and hit **Send**.
* Switch between different active chats using the listbox on the left.

---

## 🏞 Screenshots
<img width="709" height="476" alt="Client1" src="https://github.com/user-attachments/assets/9829484b-064a-47b3-999a-152d616e4fee" />
<img width="713" height="474" alt="Client2" src="https://github.com/user-attachments/assets/437a7ac2-fabf-4ee1-a922-f382ce8f53c5" />
