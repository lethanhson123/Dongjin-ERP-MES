import { Injectable } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable, Subject } from 'rxjs';
import { HubConnection, HubConnectionBuilder, HubConnectionState, LogLevel } from '@microsoft/signalr';
import { environment } from 'src/environments/environment';

export interface ChatAIRequest {
  Message: string;
  ConversationId?: number;
  ConversationCode?: string;
  Provider?: string;
  ModelId?: string;
}

export interface AttendanceRecord {
  Date: string;
  ShiftName?: string | null;
}

export interface ChatAIResponse {
  Answer?: string | null;
  AttendanceRecords: AttendanceRecord[];
}

export interface AIConversationDto {
  ID: number;
  Title: string;
  CreatedAt: string;
  UpdatedAt: string;
}

export interface AIMessageAttachmentDto {
  ID: number;
  AIMessageID: number;
  OriginalFileName: string;
  ContentType: string;
  FileSize: number;
  Url: string;
}

export interface AIMessageDto {
  ID: number;
  ConversationID: number;
  Sequence: number;
  Role: 'user' | 'assistant';
  Content: string;
  Provider?: string | null;
  ModelID?: string | null;
  CreatedAt: string;
  Attachments?: AIMessageAttachmentDto[];
}

export interface AIMessageAddedEvent {
  ConversationID: number;
  Role: 'user' | 'assistant';
  Content: string;
  Provider?: string;
  ModelID?: string;
  CreatedAt: string;
  Attachments?: AIMessageAttachmentDto[];
}

export interface ChatAIBaseResult {
  StatusCode?: number;
  Message?: string;
  BaseModel?: ChatAIResponse;
}

@Injectable({ providedIn: 'root' })
export class ChatAIService {
  private hubConnection: HubConnection | null = null;
  private connecting: Promise<void> | null = null;
  private conversationId: number | null = null;
  private readonly messageAddedSubject = new Subject<AIMessageAddedEvent>();
  readonly messageAdded$ = this.messageAddedSubject.asObservable();
  private readonly messageChunkSubject = new Subject<AIMessageAddedEvent>();
  readonly messageChunk$ = this.messageChunkSubject.asObservable();
  private readonly reconnectedSubject = new Subject<void>();
  readonly reconnected$ = this.reconnectedSubject.asObservable();
  private readonly connectionFailedSubject = new Subject<string>();
  readonly connectionFailed$ = this.connectionFailedSubject.asObservable();

  constructor(private http: HttpClient) {}

  async connectToConversation(conversationId?: number): Promise<void> {
    if (this.hubConnection?.state === HubConnectionState.Connected) return;
    if (this.connecting) return this.connecting;

    this.connecting = this.startConnection(conversationId);
    try {
      await this.connecting;
    } finally {
      this.connecting = null;
    }
  }

  private async startConnection(conversationId?: number): Promise<void> {
    if (this.hubConnection) await this.hubConnection.stop();
    const connection = new HubConnectionBuilder()
      .withUrl(`${environment.APIChatAIURL.replace(/\/api\/v1\/$/, '')}/hubs/ai-chat`, {
        accessTokenFactory: () => localStorage.getItem(environment.Token) || '',
        withCredentials: false,
      })
      .withAutomaticReconnect()
      .configureLogging(LogLevel.Warning)
      .build();

    connection.on('MessageAdded', (message: AIMessageAddedEvent) => this.messageAddedSubject.next(message));
    connection.on('MessageChunk', (message: AIMessageAddedEvent) => this.messageChunkSubject.next(message));
    connection.onreconnected(async () => {
      try {
        await this.joinMine(connection);
        this.reconnectedSubject.next();
      } catch {
        // Reconnection remains available; REST history will recover missed events.
      }
    });
    this.hubConnection = connection;
    await connection.start();
    await this.joinMine(connection);
  }

  private async joinMine(connection: HubConnection): Promise<void> {
    const token = localStorage.getItem(environment.Token);
    if (!token) throw new Error('Thiếu token đăng nhập.');
    const mine = await this.http.get<AIConversationDto>(`${environment.APIChatAIURL}AIConversations/Mine`, { headers: this.getAuthHeaders() }).toPromise();
    if (!mine) throw new Error('Không tải được hội thoại AI.');
    this.conversationId = mine.ID;
    await connection.invoke('JoinMine');
  }

  async disconnect(): Promise<void> {
    if (!this.hubConnection) return;
    const connection = this.hubConnection;
    this.hubConnection = null;
    this.conversationId = null;
    await connection.stop();
  }

  private getAuthHeaders(): HttpHeaders {
    const token = localStorage.getItem(environment.Token);
    return token ? new HttpHeaders().set('Authorization', `Bearer ${token}`) : new HttpHeaders();
  }

  getMine(): Observable<AIConversationDto> {
    return this.http.get<AIConversationDto>(`${environment.APIChatAIURL}AIConversations/Mine`, { headers: this.getAuthHeaders() });
  }

  /** Hội thoại AI đã biết (nếu đã tải trong phiên này). */
  getConversationId(): number | null {
    return this.conversationId;
  }

  getMessages(conversationId: number): Observable<AIMessageDto[]> {
    return this.http.get<AIMessageDto[]>(`${environment.APIChatAIURL}AIConversations/${conversationId}/Messages`, { headers: this.getAuthHeaders() });
  }

  getAttachmentBlob(url: string): Observable<Blob> {
    return this.http.get(url, { headers: this.getAuthHeaders(), responseType: 'blob' });
  }

  chat(message: string, conversationId: number, provider: string = 'Gemini', modelId?: string, images: File[] = []): Observable<ChatAIBaseResult> {
    const parameter = { BaseModel: { Message: message, ConversationId: conversationId, Provider: provider, ModelId: modelId } };
    const formData = new FormData();
    formData.append('BaseParameter', JSON.stringify(parameter));
    images.forEach((image) => formData.append('Images', image, image.name));
    const token = localStorage.getItem(environment.Token);
    const headers = token ? new HttpHeaders().set('Authorization', `Bearer ${token}`) : new HttpHeaders();
    return this.http.post<ChatAIBaseResult>(`${environment.APIChatAIURL}ChatAI/Chat`, formData, { headers });
  }
}
