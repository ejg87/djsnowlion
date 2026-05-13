import { Component, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

@Component({
  selector: 'app-contact',
  imports: [CommonModule, FormsModule],
  templateUrl: './contact.html',
  styleUrl: './contact.scss',
})
export class Contact {
  readonly isSubmitted = signal<boolean>(false);
  readonly isSubmitting = signal<boolean>(false);

  formData = {
    name: '',
    email: '',
    eventType: '',
    eventDate: '',
    message: '',
  };

  eventTypes = [
    'Wedding',
    'Corporate Event',
    'Birthday Party',
    'Club Night',
    'Festival',
    'Private Party',
    'Other',
  ];

  async onSubmit(): Promise<void> {
    this.isSubmitting.set(true);

    // Simulate form submission — we'll wire this to a real endpoint in Phase 8
    await new Promise((resolve) => setTimeout(resolve, 1500));

    this.isSubmitting.set(false);
    this.isSubmitted.set(true);
  }

  reset(): void {
    this.isSubmitted.set(false);
    this.formData = {
      name: '',
      email: '',
      eventType: '',
      eventDate: '',
      message: '',
    };
  }
}