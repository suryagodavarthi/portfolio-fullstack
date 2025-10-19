import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { PortfolioService } from '../../services/portfolio.service';
import { Portfolio } from '../../models/portfolio.model';

@Component({
  selector: 'app-portfolio',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './portfolio.component.html',
  styleUrls: ['./portfolio.component.css']
})
export class PortfolioComponent implements OnInit {
  portfolios: Portfolio[] = [];
  selected: Portfolio | null = null;
  loading = true;
  error = '';

  constructor(private service: PortfolioService) {}

  // New load method to fetch data
  load(): void {
    this.loading = true;
    this.error = '';
    this.service.getAll().subscribe({
      next: data => {
        this.portfolios = data;
        this.selected = data[data.length - 1] || null; // select last entered portfolio
        this.loading = false;
      },
      error: () => {
        this.error = 'Failed to load data';
        this.loading = false;
      }
    });
  }

  ngOnInit(): void {
    this.load();
  }
}
