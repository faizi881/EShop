import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';

interface HeroSlide {
  id: number;
  title: string;
  description: string;
  imageUrl: string;
  buttonText: string;
  buttonLink: string;
}

@Component({
  selector: 'app-hero-slider',
  standalone: true,
  imports: [CommonModule, RouterModule],
  templateUrl: './hero-slider.html',
  styleUrls: ['./hero-slider.less']
})
export class HeroSliderComponent implements OnInit, OnDestroy {
  currentSlide = 0;
  slides: HeroSlide[] = [
    {
      id: 1,
      title: 'Discover Amazing Products',
      description: 'Explore our curated collection of premium products designed to enhance your lifestyle.',
      imageUrl: 'https://images.unsplash.com/photo-1512436991641-6745cdb1723f?auto=format&fit=crop&w=1200&q=80',
      buttonText: 'Shop Now',
      buttonLink: '/products'
    },
    {
      id: 2,
      title: 'Quality & Innovation',
      description: 'Experience the perfect blend of cutting-edge technology and timeless craftsmanship.',
      imageUrl: 'https://images.unsplash.com/photo-1516574187841-cb9cc2ca948b?auto=format&fit=crop&w=1200&q=80',
      buttonText: 'Explore',
      buttonLink: '/products'
    },
    {
      id: 3,
      title: 'Fast & Secure Shopping',
      description: 'Shop with confidence with our secure checkout and fast, reliable delivery service.',
      imageUrl: 'https://images.unsplash.com/photo-1521334884684-d80222895322?auto=format&fit=crop&w=1200&q=80',
      buttonText: 'Get Started',
      buttonLink: '/products'
    }
  ];

  private intervalId?: number;

  ngOnInit(): void {
    this.startAutoSlide();
  }

  ngOnDestroy(): void {
    this.stopAutoSlide();
  }

  startAutoSlide(): void {
    this.intervalId = window.setInterval(() => {
      this.nextSlide();
    }, 5000);
  }

  stopAutoSlide(): void {
    if (this.intervalId) {
      clearInterval(this.intervalId);
    }
  }

  nextSlide(): void {
    this.currentSlide = (this.currentSlide + 1) % this.slides.length;
  }

  prevSlide(): void {
    this.currentSlide = this.currentSlide === 0 ? this.slides.length - 1 : this.currentSlide - 1;
  }

  goToSlide(index: number): void {
    this.currentSlide = index;
  }

  onMouseEnter(): void {
    this.stopAutoSlide();
  }

  onMouseLeave(): void {
    this.startAutoSlide();
  }

  trackBySlide(index: number, slide: HeroSlide): number {
    return slide.id;
  }
}