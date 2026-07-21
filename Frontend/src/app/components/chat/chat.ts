import { Component, inject, ChangeDetectorRef, NgZone } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ChatService } from '../../services/chat';

@Component({
  selector: 'app-chat',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './chat.html',
  styleUrls: ['./chat.css']
})
export class ChatComponent {
  private chatService = inject(ChatService);
  private cdr = inject(ChangeDetectorRef);
  private zone = inject(NgZone);

  senderId: string = 'user_' + Math.random().toString(36).substring(2, 9);
  messages: { sender: string; text: string }[] = [
    { sender: 'bot', text: 'Merhaba! Çağlayan Tesisat Akıllı Asistanına hoş geldiniz. Size nasıl yardımcı olabilirim?' }
  ];
  newMessage: string = '';

  // HTML tarafı send() beklediği için fonksiyon ismini send yaptık:
  send() {
    if (!this.newMessage.trim()) return;

    const userText = this.newMessage;
    this.messages.push({ sender: 'user', text: userText });
    this.newMessage = '';

    const requestData = { senderId: this.senderId, message: userText };

    this.chatService.sendMessage(requestData).subscribe({
      next: (response: any) => {
        this.zone.run(() => {
          const botReply = response?.reply || response?.message || (typeof response === 'string' ? response : 'Cevap alındı');
          this.messages.push({ sender: 'bot', text: botReply });
          this.cdr.detectChanges();
        });
      },
      error: (err) => {
        this.zone.run(() => {
          this.messages.push({ sender: 'bot', text: 'Sistemde geçici bir çözüm sorunu oluştu. Lütfen tekrar deneyiniz.' });
          this.cdr.detectChanges();
        });
      }
    });
  }
}