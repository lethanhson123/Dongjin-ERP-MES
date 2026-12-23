import { Component, OnInit, Inject, ElementRef, ViewChild, Renderer2, AfterViewInit, HostListener, AfterViewChecked } from '@angular/core';
import { Router, NavigationEnd, ActivatedRoute } from '@angular/router';
import { MatDialog, MatDialogConfig } from '@angular/material/dialog';
import { MatTableDataSource } from '@angular/material/table';
import { MatSort } from '@angular/material/sort';
import { MatPaginator } from '@angular/material/paginator';
import { environment } from 'src/environments/environment';
import { NotificationService } from 'src/app/shared/Notification.service';
import { DownloadService } from 'src/app/shared/Download.service';
import { BaseResult } from 'src/app/shared/ERP/BaseResult.model';

import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Subscription } from 'rxjs';

import { DomSanitizer, SafeHtml } from '@angular/platform-browser';

import { Membership } from 'src/app/shared/ERP/Membership.model';
import { MembershipService } from 'src/app/shared/ERP/Membership.service';

import { ChatHistory } from 'src/app/shared/ERP/ChatHistory.model';
import { ChatHistoryService } from 'src/app/shared/ERP/ChatHistory.service';

import { Chat } from 'src/app/shared/ERP/Chat.model';
import { ChatService } from 'src/app/shared/ERP/Chat.service';
import { AIConversationDto, AIMessageAddedEvent, AIMessageDto, ChatAIService } from 'src/app/shared/ERP/ChatAI.service';

@Component({
  selector: 'app-homepage',
  templateUrl: './homepage.component.html',
  styleUrls: ['./homepage.component.css'],
})
export class HomepageComponent implements OnInit {
  @ViewChild('SearchString') SearchString!: ElementRef;

  @ViewChild('ChatArea') ChatArea!: ElementRef;
  @ViewChild('ChatInput') ChatInput!: ElementRef;

  public IsShow: boolean = false;

  constructor(
    public ActiveRouter: ActivatedRoute,
    public Router: Router,
    private Renderer: Renderer2,
    public NotificationService: NotificationService,
    public DownloadService: DownloadService,
    public sanitizer: DomSanitizer,
    public http: HttpClient,

    public MembershipService: MembershipService,
    public ChatHistoryService: ChatHistoryService,
    public ChatService: ChatService,
    private ChatAIService: ChatAIService,
  ) {}

  public AIIsLoading = false;
  public AIError = '';
  public AIProvider = 'Gemini';
  public AIModelId = 'gemini-flash-lite-latest';
  public AIConversationId: number | null = null;
  private AIConversation: AIConversationDto | null = null;
  private aiConversationLoaded = false;
  private pollingTimer: ReturnType<typeof setInterval> | null = null;
  private readonly subscriptions = new Subscription();
  private readonly streamingAssistantMessages = new Map<string, Chat>();
  private pendingUserMessages: string[] = [];
  public AIImages: File[] = [];
  public AIImagePreviews: string[] = [];
  private imageObjectUrls = new Map<File, string>();
  public readonly pendingAttachmentPreviews = new Map<Chat, { Url: string; OriginalFileName: string; ContentType: string }[]>();
  public IsAIDragOver = false;
  public AIImageLightboxUrl: string | null = null;
  public AIImageLightboxAlt = '';

  public readonly AIModels = [
    { Provider: 'Gemini', ModelId: 'gemini-flash-lite-latest', Label: 'Gemini Flash Lite' },
    { Provider: 'OpenRouter', ModelId: 'nvidia/nemotron-3.5-lightning:free', Label: 'Nemotron 3.5 Lightning (Free)' },
    { Provider: 'OpenRouter', ModelId: 'nvidia/nemotron-3-ultra-550b-a55b:free', Label: 'Nemotron 3 Ultra 550B (Free)' },
    { Provider: 'OpenRouter', ModelId: 'baidu/ernie-5.5-flash-preview:free', Label: 'ERNIE 5.5 Flash Preview (Free)' },
    { Provider: 'OpenRouter', ModelId: 'recursive/flint-v1.0:free', Label: 'Flint v1.0 (Free)' },
    { Provider: 'OpenRouter', ModelId: 'inclusionai/ling-3.2-flash:free', Label: 'Ling 3.2 Flash (Free)' },
    { Provider: 'OpenRouter', ModelId: 'nvidia/nemotron-3-nano-omni-30b-a3b-reasoning:free', Label: 'Nemotron 3 Nano Omni 30B (Free)' },
    { Provider: 'OpenRouter', ModelId: 'nvidia/nemotron-3.5-super-vl:free', Label: 'Nemotron 3.5 Super VL (Free)' },
    { Provider: 'OpenRouter', ModelId: 'liquid/lfm-3-1.7b:free', Label: 'LFM 3 1.7B (Free)' },
    { Provider: 'Groq', ModelId: 'qwen/qwen3.8-27b', Label: 'Qwen 3.8 27B (Groq)' },
    { Provider: 'Groq', ModelId: 'openai/gpt-oss-120b', Label: 'GPT OSS 120B (Groq)' },
    { Provider: 'Groq', ModelId: 'openai/gpt-oss-20b', Label: 'GPT OSS 20B (Groq)' },
    { Provider: 'Groq', ModelId: 'openai/gpt-oss-safeguard-20b', Label: 'GPT OSS Safeguard 20B (Groq)' },
    { Provider: 'Groq', ModelId: 'allam-2-7b', Label: 'Allam 2 7B (Groq)' },
  ];

  AddAIImages(files: FileList | File[]): void {
    for (const file of Array.from(files)) {
      if (!/^image\/(jpeg|png|webp)$/i.test(file.type) || file.size > 10 * 1024 * 1024) {
        this.AIError = 'Chỉ nhận ảnh JPG, PNG, WebP tối đa 10 MB mỗi ảnh.';
        continue;
      }
      if (this.AIImages.length >= 4) {
        this.AIError = 'Tối đa 4 ảnh cho mỗi tin nhắn.';
        break;
      }
      this.AIImages.push(file);
      const reader = new FileReader();
      reader.onload = () => {
        const previewUrl = String(reader.result || '');
        if (!previewUrl) return;
        this.imageObjectUrls.set(file, previewUrl);
        const currentIndex = this.AIImages.indexOf(file);
        if (currentIndex >= 0) this.AIImagePreviews[currentIndex] = previewUrl;
      };
      reader.readAsDataURL(file);
      this.AIImagePreviews.push('');
      this.AIError = '';
    }
  }

  RemoveAIImage(index: number): void {
    const file = this.AIImages[index];
    if (file) this.imageObjectUrls.delete(file);
    this.AIImages.splice(index, 1);
    this.AIImagePreviews.splice(index, 1);
  }

  ClearAIImages(): void {
    this.imageObjectUrls.clear();
    this.AIImages = [];
    this.AIImagePreviews = [];
  }

  AIImageInputChange(event: Event): void {
    const input = event.target as HTMLInputElement;
    if (input.files) this.AddAIImages(input.files);
    input.value = '';
  }

  AIDragOver(event: DragEvent): void {
    if (!this.IsAIConversation()) return;
    event.preventDefault();
    this.IsAIDragOver = true;
  }

  AIDragLeave(event: DragEvent): void {
    event.preventDefault();
    this.IsAIDragOver = false;
  }

  AIDrop(event: DragEvent): void {
    if (!this.IsAIConversation()) return;
    event.preventDefault();
    this.IsAIDragOver = false;
    if (event.dataTransfer?.files) this.AddAIImages(event.dataTransfer.files);
  }

  OpenAIImage(url: string, alt: string): void {
    this.AIImageLightboxUrl = url;
    this.AIImageLightboxAlt = alt;
  }

  CloseAIImage(): void {
    this.AIImageLightboxUrl = null;
    this.AIImageLightboxAlt = '';
  }

  AIModelChange(modelId: string): void {
    const selected = this.AIModels.find((model) => model.ModelId === modelId);
    if (selected) {
      this.AIProvider = selected.Provider;
      this.AIModelId = selected.ModelId;
    }
  }

  ngOnInit(): void {}
  ngOnDestroy(): void {
    if (this.pollingTimer) clearInterval(this.pollingTimer);
    this.subscriptions.unsubscribe();
    this.ClearAIImages();
    this.pendingAttachmentPreviews.clear();
    this.ChatAIService.disconnect().catch(() => {});
  }
  ngAfterViewInit() {
    this.ChatService.BaseParameter.Count = 0;
    this.SearchString.nativeElement.focus();
    this.StartTimer();
    // Load the AI conversation from AIConversation before selecting/loading chats.
    this.LoadAIConversation();
    this.tryConnectAIHub();
    this.subscriptions.add(this.ChatAIService.reconnected$.subscribe(() => {
      if (this.AIConversationId !== null) this.ChatAIService.getMessages(this.AIConversationId).subscribe({
        next: (messages) => {
          this.ChatService.List = messages.map((message) => ({
            ParentID: message.Role === 'assistant' ? 0 : this.MembershipService.BaseParameter.BaseModel.ID,
            ParentName: message.Role === 'assistant' ? 'Dongjin AI' : this.MembershipService.BaseParameter.BaseModel.Name,
            Display: message.Role === 'assistant' ? 'Dongjin AI' : this.MembershipService.BaseParameter.BaseModel.UserName,
            FileName: message.Role === 'assistant' ? environment.ChatAILogoURL : this.MembershipService.BaseParameter.BaseModel.FileName,
            Name: message.Content,
            UpdateDate: new Date(message.CreatedAt),
            Active: message.Role !== 'assistant',
            Attachments: (message.Attachments || []).map((attachment) => ({ ...attachment, Url: this.GetAbsoluteAttachmentUrl(attachment.Url) })),
          } as Chat));
          this.LoadAttachmentImages(this.ChatService.List);
        },
      });
    }));
    this.subscriptions.add(this.ChatAIService.messageChunk$.subscribe((message: AIMessageAddedEvent) => {
      if (message.ConversationID !== this.AIConversationId || message.Role !== 'assistant' || !message.Content) return;
      const key = `${message.ConversationID}:${new Date(message.CreatedAt).getTime()}`;
      let assistantChat = this.streamingAssistantMessages.get(key);
      if (assistantChat) {
        assistantChat.Name += message.Content;
      } else {
        assistantChat = {
          ParentID: 0,
          ParentName: 'Dongjin AI',
          Display: 'Dongjin AI',
          FileName: environment.ChatAILogoURL,
          Code: this.ChatHistoryService.BaseParameter.BaseModel.Code,
          Name: message.Content,
          UpdateDate: new Date(message.CreatedAt),
          Active: false,
        } as Chat;
        this.streamingAssistantMessages.set(key, assistantChat);
        this.ChatService.List.push(assistantChat);
      }
      this.ScrollToBottomIfAlreadyAtBottom();
    }));
    this.subscriptions.add(this.ChatAIService.messageAdded$.subscribe((message: AIMessageAddedEvent) => {
      if (message.ConversationID !== this.AIConversationId || !message.Content) return;
      if (message.Role === 'assistant') {
        const key = `${message.ConversationID}:${new Date(message.CreatedAt).getTime()}`;
        const streamed = this.streamingAssistantMessages.get(key);
        if (streamed) {
          streamed.Name = message.Content;
          this.streamingAssistantMessages.delete(key);
          return;
        }
      } else {
        const pending = this.ChatService.List.find((chat) => chat.Active && chat.Name === message.Content && this.pendingAttachmentPreviews.has(chat));
        if (pending) {
          if (message.Attachments?.length) {
            (pending as any).Attachments = message.Attachments.map((attachment) => ({ ...attachment, Url: this.GetAbsoluteAttachmentUrl(attachment.Url) }));
            this.pendingAttachmentPreviews.delete(pending);
          }
          return;
        }
        const existing = this.ChatService.List.some((chat) => chat.Active && chat.Name === message.Content && Math.abs(new Date(chat.UpdateDate || 0).getTime() - new Date(message.CreatedAt).getTime()) < 5000);
        if (existing) return;
      }
      this.ChatService.List.push({
        ParentID: message.Role === 'assistant' ? 0 : this.MembershipService.BaseParameter.BaseModel.ID,
        ParentName: message.Role === 'assistant' ? 'Dongjin AI' : this.MembershipService.BaseParameter.BaseModel.Name,
        Display: message.Role === 'assistant' ? 'Dongjin AI' : this.MembershipService.BaseParameter.BaseModel.UserName,
        FileName: message.Role === 'assistant' ? environment.ChatAILogoURL : this.MembershipService.BaseParameter.BaseModel.FileName,
        Name: message.Content,
        UpdateDate: new Date(message.CreatedAt),
        Active: message.Role !== 'assistant',
      } as Chat);
      this.ScrollToBottomIfAlreadyAtBottom();
    }));
    this.SearchStringFocus();
  }
  ngAfterViewChecked() {}
  ScrollToBottom(): void {
    try {
      this.ChatArea.nativeElement.scrollTop = this.ChatArea.nativeElement.scrollHeight;
    } catch (err) {}
  }
  private ScrollToBottomIfAlreadyAtBottom(): void {
    try {
      const element = this.ChatArea.nativeElement as HTMLElement;
      const wasAtBottom = element.scrollHeight - element.scrollTop - element.clientHeight < 40;
      if (wasAtBottom) {
        element.scrollTop = element.scrollHeight;
      }
    } catch (err) {}
  }
  SearchStringFocus() {
    setTimeout(() => {
      if (this.SearchString && this.SearchString.nativeElement) {
        this.SearchString.nativeElement.focus();
      }
    }, 100);
  }
  StartTimer() {
    this.pollingTimer = setInterval(() => {
      if (!this.IsAIConversation()) {
        this.ChatHistorySearch();
        this.ChatSearch();
      }
    }, 2000);
  }

  private IsAIConversation(): boolean {
    return this.ChatHistoryService.BaseParameter.BaseModel?.IsAI === true;
  }
  private BuildAIChatHistory(conversation: AIConversationDto): ChatHistory {
    return {
      Code: conversation.ID.toString(),
      Name: conversation.Title || 'Dongjin AI',
      Description: 'Hãy trò chuyện với tôi',
      FileName: environment.ChatAILogoURL,
      SortOrder: 0,
      RowVersion: 0,
      IsAI: true,
      UpdateDate: new Date(conversation.UpdatedAt),
      Active: false,
    } as ChatHistory;
  }
  private ApplyAIConversation(conversation: AIConversationDto): void {
    this.AIConversation = conversation;
    this.AIConversationId = conversation.ID;
    const history = this.ChatHistoryService;
    if (!history.List) history.List = [];
    const existing = history.List.find((item) => item.IsAI);
    if (existing) {
      const wasSelected = history.BaseParameter.BaseModel?.IsAI === true;
      existing.Code = conversation.ID.toString();
      existing.Name = conversation.Title || 'Dongjin AI';
      existing.UpdateDate = new Date(conversation.UpdatedAt);
      if (wasSelected) {
        history.BaseParameter.BaseModel = existing;
        if (this.ChatService.List?.length === 0) this.ChatSearch();
      }
      return;
    }
    const aiHistory = this.BuildAIChatHistory(conversation);
    history.List.unshift(aiHistory);
    if (!history.BaseParameter.BaseModel?.IsAI) {
      this.ChatHistoryChange(aiHistory);
    }
  }
  private SetAIConversationCode(conversation: AIConversationDto | null): void {
    const aiHistory = this.ChatHistoryService.List?.find((item) => item.IsAI);
    if (aiHistory) aiHistory.Code = conversation ? conversation.ID.toString() : '';
  }
  private LoadAIConversation(): void {
    if (this.aiConversationLoaded) return;
    this.aiConversationLoaded = true;
    this.ChatAIService.getMine().subscribe({
      next: (conversation) => {
        this.ApplyAIConversation(conversation);
        this.ChatHistorySearch();
        this.tryConnectAIHub();
      },
      error: (err) => {
        // Không có hội thoại trong AIConversation thì ẩn mục AI khỏi sidebar.
        this.AIConversation = null;
        this.AIConversationId = null;
        this.AIError = err?.error?.Message || err?.error?.Detail || `Không tải được hội thoại AI (HTTP ${err?.status || 'unknown'}).`;
        this.SetAIConversationCode(null);
        if (this.ChatHistoryService.List?.length === 0) this.ChatHistorySearch();
      },
    });
  }

  private tryConnectAIHub(): void {
    this.ChatAIService.connectToConversation(this.AIConversationId ?? undefined).catch(() => {
      this.AIError = 'Không thể kết nối realtime AI; tin nhắn vẫn có thể gửi qua API.';
    });
  }
  GetSafeHtml(html: string): SafeHtml {
    return this.sanitizer.bypassSecurityTrustHtml(html);
  }
  FormatAIAnswer(answer: string): string {
    const escaped = (answer || '').replace(/&/g, '&amp;').replace(/</g, '&lt;').replace(/>/g, '&gt;');
    return escaped
      .replace(/\*\*(.*?)\*\*/g, '<strong>$1</strong>')
      .replace(/(https?:\/\/[^\s<]+)/g, '<a href="$1" target="_blank" rel="noopener noreferrer">$1</a>');
  }
  ChatChange(event, files: FileList) {
    if (files) {
      this.ChatService.FileToUpload = files;
      this.ChatService.BaseParameter.Event = event;
      this.ChatSave();
    }
  }
  ChatHistorySearch() {
    if (this.MembershipService.BaseParameter.BaseModel.ID > 0) {
      this.ChatHistoryService.BaseParameter.URL =
        this.ChatHistoryService.APIRootURL + environment.ChatHistory + '/' + this.MembershipService.BaseParameter.BaseModel.ID + '.json?v=' + new Date().getTime();
      const headers = new HttpHeaders().set('Cache-Control', 'no-cache, no-store, must-revalidate').set('Pragma', 'no-cache').set('Expires', '0');
      const selectedCode = this.ChatService.BaseParameter.Code;
      const selectedWasAI = this.ChatHistoryService.BaseParameter.BaseModel?.IsAI === true;
      this.http.get<ChatHistory[]>(this.ChatHistoryService.BaseParameter.URL, { headers }).subscribe({
        next: (res) => {
          this.ChatHistoryService.List01 = (res || []).sort((a, b) => ((a.SortOrder ?? 0) > (b.SortOrder ?? 0) ? 1 : -1));
          this.ChatHistoryService.List = [];
          // Hội thoại AI lấy từ bảng AIConversation; không dùng Code/SortOrder/Name của file JSON.
          // File JSON chỉ còn giữ hội thoại nhóm (SortOrder > 0).
          const membershipId = this.MembershipService.BaseParameter.BaseModel.ID.toString();
          const aiJSON = this.ChatHistoryService.List01.find((o) => o.Code == membershipId) ?? this.ChatHistoryService.List01.find((o) => o.Name === 'Dongjin AI');
          if (this.AIConversation) {
            const aiHistory = aiJSON ?? this.BuildAIChatHistory(this.AIConversation);
            aiHistory.IsAI = true;
            aiHistory.Code = this.AIConversation.ID.toString();
            aiHistory.Name = this.AIConversation.Title || 'Dongjin AI';
            aiHistory.UpdateDate = new Date(this.AIConversation.UpdatedAt);
            this.ChatHistoryService.List.push(aiHistory);
          }
          this.ChatHistoryService.List02 = this.ChatHistoryService.List01.filter((o) => o !== aiJSON && (o.SortOrder ?? 0) > 0);
          this.ChatHistoryService.List02 = this.ChatHistoryService.List02.sort((a, b) => (a.UpdateDate < b.UpdateDate ? 1 : -1));
          for (let i = 0; i < this.ChatHistoryService.List02.length; i++) {
            this.ChatHistoryService.List02[i].Active = false;
            this.ChatHistoryService.List02[i].IsAI = false;
            this.ChatHistoryService.List.push(this.ChatHistoryService.List02[i]);
          }
          const aiEntry = this.ChatHistoryService.List.find((o) => o.IsAI);
          const selectedHistory = selectedCode
            ? this.ChatHistoryService.List.find((o) => o.Code == selectedCode && (selectedWasAI || !o.IsAI))
            : undefined;
          const target = selectedHistory ?? aiEntry ?? this.ChatHistoryService.List[0];
          if (target) {
            const wasAlreadySelected = this.ChatHistoryService.BaseParameter.BaseModel?.Code === target.Code;
            this.ChatHistoryService.BaseParameter.BaseModel = target;
            if (!wasAlreadySelected) {
              this.ChatHistoryChange(target);
            }
          }
        },
        error: (err) => {},
      });
    }
  }
  private LoadAttachmentImages(chats: Chat[]): void {
    // Attachments now use public static-file URLs under wwwroot, so bind those URLs
    // directly rather than fetching blobs and creating Angular-unsafe blob: URLs.
    for (const chat of chats) {
      const attachments = (chat as any).Attachments as { Url: string }[] | undefined;
      if (!attachments?.length) continue;
      for (const attachment of attachments) {
        if (attachment.Url) attachment.Url = this.GetAbsoluteAttachmentUrl(attachment.Url);
      }
    }
  }

  private GetAbsoluteAttachmentUrl(url: string): string {
    if (/^https?:\/\//i.test(url)) return url;
    const apiRoot = environment.APIChatAIURL.replace(/\/api\/v1\/?$/, '');
    return new URL(url, `${apiRoot}/`).toString();
  }

  ChatHistoryChange(ChatHistory: ChatHistory) {
    this.SearchString.nativeElement.focus();
    for (let i = 0; i < this.ChatHistoryService.List.length; i++) {
      this.ChatHistoryService.List[i].Active = false;
    }
    ChatHistory.Active = true;
    this.ChatHistoryService.BaseParameter.BaseModel = ChatHistory;
    this.ChatSearch();
  }

  ChatSearch() {
    if (this.ChatHistoryService.BaseParameter.BaseModel.Code && this.ChatHistoryService.BaseParameter.BaseModel.Code.length > 0) {
      this.ChatService.BaseParameter.Code = this.ChatHistoryService.BaseParameter.BaseModel.Code;
      this.ChatService.BaseParameter.ID = this.MembershipService.BaseParameter.BaseModel.ID;
      const isAIConversation = this.IsAIConversation();
      if (isAIConversation) {
        if (this.AIConversationId === null) return;
        const requestedConversationId = this.AIConversationId;
        this.ChatAIService.getMessages(requestedConversationId).subscribe({
          next: (messages) => {
            if (requestedConversationId !== this.AIConversationId || !this.IsAIConversation()) return;
            const persistedMessages = messages.map((message) => ({
              ParentID: message.Role === 'assistant' ? 0 : this.MembershipService.BaseParameter.BaseModel.ID,
              ParentName: message.Role === 'assistant' ? 'Dongjin AI' : this.MembershipService.BaseParameter.BaseModel.Name,
              Display: message.Role === 'assistant' ? 'Dongjin AI' : this.MembershipService.BaseParameter.BaseModel.UserName,
              FileName: message.Role === 'assistant' ? environment.ChatAILogoURL : this.MembershipService.BaseParameter.BaseModel.FileName,
              Name: message.Content,
              UpdateDate: new Date(message.CreatedAt),
              Active: message.Role !== 'assistant',
              Attachments: (message.Attachments || []).map((attachment) => ({ ...attachment, Url: this.GetAbsoluteAttachmentUrl(attachment.Url) })),
            } as Chat));
            const pendingLocalMessages = this.ChatService.List.filter((chat) => this.pendingUserMessages.includes(chat.Name));
            const merged = [...persistedMessages];
            for (const pending of pendingLocalMessages) {
              if (!merged.some((chat) => chat.Name === pending.Name && chat.Active)) merged.push(pending);
            }
            this.ChatService.List = merged.sort((a, b) => new Date(a.UpdateDate || 0).getTime() - new Date(b.UpdateDate || 0).getTime());
            this.LoadAttachmentImages(this.ChatService.List);
            this.ScrollToBottomIfAlreadyAtBottom();
          },
          error: () => {},
        });
        return;
      }
      this.ChatService.BaseParameter.URL = this.ChatService.APIRootURL + environment.Chat + '/' + this.ChatService.BaseParameter.Code + '.json?v=' + new Date().getTime();
      const headers = new HttpHeaders().set('Cache-Control', 'no-cache, no-store, must-revalidate').set('Pragma', 'no-cache').set('Expires', '0');
      this.http.get<Chat[]>(this.ChatService.BaseParameter.URL, { headers }).subscribe({
        next: (res) => {
          this.ChatService.List = res;
          this.ChatService.List = this.ChatService.List.sort((a, b) => (a.UpdateDate > b.UpdateDate ? 1 : -1));
          for (let i = 0; i < this.ChatService.List.length; i++) {
            const isAIConversation = this.IsAIConversation();
            const isAIResponse = isAIConversation && this.ChatService.List[i].Display === 'Dongjin AI';
            if (isAIResponse) {
              this.ChatService.List[i].Active = false;
            } else {
              this.ChatService.List[i].Active = this.ChatService.List[i].ParentID == this.ChatService.BaseParameter.ID;
            }
          }          
          // if (this.ChatService.BaseParameter.Count != this.ChatService.List.length) {
          //   this.ChatService.BaseParameter.Count = this.ChatService.List.length;
          //   this.ChatHistorySearch();
          // }          
          this.ScrollToBottomIfAlreadyAtBottom();
        },
        error: (err) => {},
      });
    }
  }
  ChatSave() {
    if (this.AIIsLoading) return;
    const isAIConversation = this.IsAIConversation();
    if (isAIConversation && this.ChatService.FileToUpload?.length) {
      this.AIError = 'Không hỗ trợ gửi tệp trong cuộc trò chuyện AI.';
      this.ChatService.FileToUpload = null;
      return;
    }
    this.ChatService.BaseParameter.SearchString = this.SearchString.nativeElement.innerHTML;
    if (this.ChatService.BaseParameter.SearchString && this.ChatService.BaseParameter.SearchString.length > 0) {
      if (this.ChatService.BaseParameter.SearchString.includes('<img')) {
      } else {
        this.ChatService.BaseParameter.SearchString = this.SearchString.nativeElement.innerText;
      }
      if (isAIConversation && (!this.ChatService.BaseParameter.SearchString?.trim()) && this.AIImages.length === 0) return;
      this.ChatService.BaseParameter.BaseModel = {
        ParentID: this.MembershipService.BaseParameter.BaseModel.ID,
        ParentName: this.MembershipService.BaseParameter.BaseModel.Name,
        Display: this.MembershipService.BaseParameter.BaseModel.UserName,
        FileName: this.MembershipService.BaseParameter.BaseModel.FileName,
        Code: this.ChatService.BaseParameter.Code,
        Name: this.ChatService.BaseParameter.SearchString,
        UpdateDate: new Date(),
        Active: true,
      };
      if (!isAIConversation) this.ChatService.List.push(this.ChatService.BaseParameter.BaseModel);
      if (isAIConversation) {
        const prompt = this.ChatService.BaseParameter.SearchString;
        if (!prompt?.trim() && this.AIImages.length === 0) return;
        if (this.AIConversationId === null) {
          this.AIError = 'Chưa tải được cuộc trò chuyện AI. Vui lòng thử lại.';
          return;
        }
        this.SearchString.nativeElement.innerHTML = environment.InitializationString;
        this.SearchString.nativeElement.innerText = environment.InitializationString;
        const sentPrompt = prompt?.trim() || 'Hãy mô tả và đọc các thông tin có trong ảnh.';
        const imagesToSend = [...this.AIImages];
        const previewUrlsToSend = imagesToSend.map((file) => ({
          Url: this.imageObjectUrls.get(file) || '',
          OriginalFileName: file.name,
          ContentType: file.type,
        }));
        this.pendingUserMessages.push(sentPrompt);
        const userChat = this.ChatService.BaseParameter.BaseModel as Chat;
        userChat.Name = sentPrompt;
        (userChat as any).Attachments = previewUrlsToSend;
        this.ChatService.List.push(userChat);
        this.pendingAttachmentPreviews.set(userChat, (userChat as any).Attachments);
        // Clear the picker; this chat retains its independent data-URL previews.
        this.ClearAIImages();
        this.AIIsLoading = true;
        this.AIError = '';
        this.ChatAIService.chat(sentPrompt, this.AIConversationId, this.AIProvider, this.AIModelId, imagesToSend).subscribe({
          next: (result) => {
            const answer = result?.BaseModel?.Answer;
            this.pendingUserMessages = this.pendingUserMessages.filter((content) => content !== sentPrompt);
            if (!answer) return;
            if (this.ChatService.List.some((chat) => chat.Display === 'Dongjin AI' && chat.Name === answer)) return;
            const answerChat = {
              ParentID: 0,
              ParentName: 'Dongjin AI',
              Display: 'Dongjin AI',
              FileName: environment.ChatAILogoURL,
              Code: this.ChatHistoryService.BaseParameter.BaseModel.Code,
              Name: answer,
              UpdateDate: new Date(),
              Active: false,
            } as Chat;
            this.ChatService.List.push(answerChat);
            this.ScrollToBottomIfAlreadyAtBottom();
          },
          error: (err) => {
            const message = err?.error?.Message || err?.error?.Detail || '';
            const isRateLimited = err?.status === 429 || /429|rate.?limit|temporarily rate-limited|quá tải/i.test(message);
            this.AIError = isRateLimited
              ? 'Model AI đang quá tải hoặc hết lượt miễn phí. Hãy chọn model khác rồi gửi lại câu hỏi.'
              : (message || 'Không thể gửi câu hỏi đến AI.');
          },
          complete: () => { this.AIIsLoading = false; },
        });
        this.SearchString.nativeElement.focus();
        this.IsShow = false;
        return;
      }
    }
    if (this.ChatService.FileToUpload) {
      if (this.ChatService.FileToUpload.length > 0) {
        for (var i = 0; i < this.ChatService.FileToUpload.length; i++) {
          this.ChatService.BaseParameter.BaseModel = {
            ParentID: this.MembershipService.BaseParameter.BaseModel.ID,
            ParentName: this.MembershipService.BaseParameter.BaseModel.Name,
            Display: this.MembershipService.BaseParameter.BaseModel.UserName,
            FileName: this.MembershipService.BaseParameter.BaseModel.FileName,
            Code: this.ChatService.BaseParameter.Code,
            Name: this.ChatService.FileToUpload[i].name,
            UpdateDate: new Date(),
            Active: true,
          };
          this.ChatService.List.push(this.ChatService.BaseParameter.BaseModel);
        }
      }
    }
    this.ChatService.SaveAndUploadFilesAsync().subscribe(
      (res) => {
        this.ChatService.FileToUpload = null;
        //this.ChatHistorySearch();
      },
      (err) => {},
      () => {},
    );
    this.ChatService.BaseParameter.SearchString = environment.InitializationString;
    this.SearchString.nativeElement.innerHTML = this.ChatService.BaseParameter.SearchString;
    this.SearchString.nativeElement.innerText = this.ChatService.BaseParameter.SearchString;
    this.SearchString.nativeElement.focus();
    this.IsShow = false;
  }
  ImagePaste(event: ClipboardEvent) {
    const items = event.clipboardData?.items;
    if (!items) return;
    for (let i = 0; i < items.length; i++) {
      if (!items[i].type.toLowerCase().startsWith('image/')) continue;
      const blob = items[i].getAsFile();
      if (!blob) continue;
      event.preventDefault();
      if (this.IsAIConversation()) {
        const extension = blob.type.split('/')[1] || 'png';
        const imageFile = new File([blob], `pasted-image-${Date.now()}.${extension}`, { type: blob.type });
        this.AddAIImages([imageFile]);
      } else {
        const reader = new FileReader();
        reader.onload = () => {
          const dataUrl = String(reader.result || '');
          if (dataUrl) document.execCommand('insertHTML', false, `<img src="${dataUrl}" style="max-width: 250px; max-height: 250px; border-radius: 6px; margin: 4px 0;" />`);
        };
        reader.readAsDataURL(blob);
      }
      return;
    }
  }
  MembershipSelect(Membership: any) {
    const el = this.SearchString.nativeElement;
    let currentHtml = el.innerHTML;
    const lastAtIndex = currentHtml.lastIndexOf('@');
    if (lastAtIndex !== -1) {
      const baseText = currentHtml.substring(0, lastAtIndex);
      el.innerHTML = baseText + `<b>(@${Membership.UserName}-${Membership.Name})</b>&nbsp;`;
    } else {
      el.innerHTML += `<b>(@${Membership.UserName}-${Membership.Name})</b>&nbsp;`;
    }
    this.placeCaretAtEnd(el);
  }
  private placeCaretAtEnd(el: HTMLElement): void {
    el.focus();
    if (typeof window.getSelection !== 'undefined' && typeof document.createRange !== 'undefined') {
      const range = document.createRange();
      range.selectNodeContents(el);
      range.collapse(false);
      const selection = window.getSelection();
      if (selection) {
        selection.removeAllRanges();
        selection.addRange(range);
      }
    }
    this.IsShow = false;
  }
  ChatKeyUp(event: KeyboardEvent) {
    if (this.SearchString.nativeElement.innerText.includes('@')) {
      this.IsShow = true;
    } else {
      this.IsShow = false;
    }
    if (this.SearchString.nativeElement.innerText.includes('@') && this.SearchString.nativeElement.innerText.length > 2) {
      let text = this.SearchString.nativeElement.innerText;
      let SearchString = text.split('@')[text.split('@').length - 1];
      this.ChatHistoryService.BaseParameter.BaseModel.ListChatMembershipFilter = this.ChatHistoryService.BaseParameter.BaseModel.ListChatMembership.filter(
        (o) => (o.UserName && o.UserName.includes(SearchString)) || (o.Search && o.Search.includes(SearchString)),
      );
    } else {
      this.ChatHistoryService.BaseParameter.BaseModel.ListChatMembershipFilter = this.ChatHistoryService.BaseParameter.BaseModel.ListChatMembership;
    }
  }
}
