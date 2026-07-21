export interface ChatRequest {
  senderId: string;
  message: string;
}

export interface ChatResponse {
  reply: string;
}

export interface Message {
  text: string;
  isUser: boolean;
  date: Date;
}