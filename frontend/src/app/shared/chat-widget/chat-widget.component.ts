import { CommonModule } from '@angular/common';
import { Component, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

interface Message {
  sender: 'assistant' | 'visitor';
  text: string;
}

@Component({
  selector: 'tri-chat-widget',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './chat-widget.component.html',
  styleUrl: './chat-widget.component.scss'
})
export class ChatWidgetComponent {
  readonly isOpen = signal(false);
  readonly draft = signal('');
  readonly messages = signal<Message[]>([
    {
      sender: 'assistant',
      text: 'Welcome to TRINETRA IT SOLUTIONS. Share what you want to build and we will guide you.'
    }
  ]);

  toggle(): void {
    this.isOpen.update((value) => !value);
  }

  send(): void {
    const message = this.draft().trim();
    if (!message) {
      return;
    }

    this.messages.update((items) => [
      ...items,
      { sender: 'visitor', text: message },
      { sender: 'assistant', text: 'Our team can help with that. Please share your email or phone for a consultation.' }
    ]);
    this.draft.set('');
  }
}

