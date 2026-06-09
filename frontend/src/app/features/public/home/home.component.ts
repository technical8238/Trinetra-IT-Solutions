import { CommonModule } from '@angular/common';
import { Component, computed, signal } from '@angular/core';
import { RouterLink } from '@angular/router';

interface Service {
  title: string;
  summary: string;
  icon: string;
}

interface Counter {
  label: string;
  value: number;
  suffix: string;
}

interface PortfolioItem {
  name: string;
  category: string;
  stack: string[];
  description: string;
}

interface Testimonial {
  name: string;
  company: string;
  position: string;
  rating: number;
  feedback: string;
}

interface TeamMember {
  name: string;
  position: string;
  bio: string;
  linkedin: string;
}

@Component({
  selector: 'tri-home',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss'
})
export class HomeComponent {
  readonly services = signal<Service[]>([
    { title: 'Custom Software Development', summary: 'Reliable business platforms built around your workflows.', icon: '' },
    { title: 'Angular Development', summary: 'SSR, PWA, dashboards, portals, and design systems.', icon: '' },
    { title: '.NET Development', summary: 'Secure APIs, clean architecture, integrations, and automation.', icon: '󰌗' },
    { title: 'Cloud Solutions', summary: 'Azure deployment, containers, CI/CD, and observability.', icon: '󰖔' },
    { title: 'AI Solutions', summary: 'Chat assistants, knowledge search, scoring, and operations intelligence.', icon: '󰌃' },
    { title: 'Digital Transformation', summary: 'Modernization roadmaps with measurable business outcomes.', icon: '󰍹' }
  ]);

  readonly counters = signal<Counter[]>([
    { label: 'Projects Delivered', value: 320, suffix: '+' },
    { label: 'Years Experience', value: 12, suffix: '+' },
    { label: 'Client Satisfaction', value: 98, suffix: '%' },
    { label: '24/7 Support', value: 24, suffix: '/7' }
  ]);

  readonly portfolioItems = signal<PortfolioItem[]>([
    { name: 'Omni-Commerce Portal', category: 'Web', stack: ['Angular', '.NET', 'Azure'], description: 'A secure enterprise portal with CRM sync and automated workflows.' },
    { name: 'AI Sales Assistant', category: 'AI', stack: ['OpenAI', 'Azure', 'Angular'], description: 'Conversational AI for lead qualification and knowledge-powered support.' },
    { name: 'Cloud Analytics Hub', category: 'Cloud', stack: ['Azure', 'SQL Server', 'Docker'], description: 'A scalable analytics platform with realtime dashboards and data pipelines.' },
    { name: 'Customer Success CRM', category: 'Web', stack: ['Angular', '.NET', 'Tailwind'], description: 'A modern CRM system built for customer teams and growth operations.' },
    { name: 'Intelligent Scheduling', category: 'AI', stack: ['OpenAI', 'Angular', 'PrimeNG'], description: 'Smart booking and consultation automation for enterprise services.' },
    { name: 'Secure Client Portal', category: 'Cloud', stack: ['Azure', '.NET', 'SQL Server'], description: 'A digital portal for clients, content, support, and contract management.' }
  ]);

  readonly portfolioCategories = signal<string[]>(['All', 'Web', 'AI', 'Cloud']);
  readonly selectedCategory = signal('All');
  readonly filteredPortfolio = computed(() =>
    this.portfolioItems().filter((item) =>
      this.selectedCategory() === 'All' || item.category === this.selectedCategory()
    )
  );

  readonly testimonials = signal<Testimonial[]>([
    {
      name: 'Priya Shah',
      company: 'Apex Finance',
      position: 'VP of Technology',
      rating: 5,
      feedback: 'TRINETRA delivered a secure cloud platform that accelerated our digital roadmap and improved team productivity.'
    },
    {
      name: 'Rahul Mehta',
      company: 'Vertex Health',
      position: 'Head of Operations',
      rating: 5,
      feedback: 'The AI assistant they built reduced support routing time by 40% and created a more modern customer experience.'
    },
    {
      name: 'Asha Patel',
      company: 'Nova Logistics',
      position: 'Director of IT',
      rating: 4,
      feedback: 'A reliable partner for enterprise software and cloud migration with excellent communication.'
    }
  ]);

  readonly teamMembers = signal<TeamMember[]>([
    {
      name: 'Amit Desai',
      position: 'Founder & CEO',
      bio: 'Driving digital transformation with enterprise-grade engineering and strategy.',
      linkedin: '#'
    },
    {
      name: 'Neha Baxi',
      position: 'Head of Product',
      bio: 'Building product experiences that align with business goals and market needs.',
      linkedin: '#'
    },
    {
      name: 'Rohan Patel',
      position: 'Lead Architect',
      bio: 'Designing secure, scalable cloud systems and modern architecture patterns.',
      linkedin: '#'
    },
    {
      name: 'Sara Iyer',
      position: 'AI Solutions Lead',
      bio: 'Turning advanced AI into practical automation and customer-facing intelligence.',
      linkedin: '#'
    }
  ]);

  readonly modules = signal([
    'CMS', 'Lead Scoring', 'CRM Sync', 'Booking', 'AI Chat', 'Live Chat',
    'Client Portal', 'Resources', 'Whitepapers', 'Events', 'Webinars', 'Analytics'
  ]);

  readonly industries = signal(['Healthcare', 'Finance', 'Retail', 'Manufacturing', 'Education', 'Logistics']);
  readonly technologies = signal(['Angular', '.NET', 'Azure', 'SQL Server', 'Docker', 'OpenAI', 'Tailwind', 'PrimeNG']);

  setPortfolioCategory(category: string): void {
    this.selectedCategory.set(category);
  }
}
