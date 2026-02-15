import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router } from '@angular/router';

interface MenuItem {
  id: number;
  name: string;
  description: string;
  price: number;
  category: string;
  image: string;
  popular: boolean;
}

@Component({
  selector: 'app-normal-client',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './normal-client.component.html',
  styleUrl: './normal-client.component.css'
})
export class NormalClientComponent {
  menuItems: MenuItem[] = [
    {
      id: 1,
      name: 'Lasaña de la Casa',
      description: 'Lasaña tradicional con carne, queso y salsa bechamel',
      price: 12.99,
      category: 'Platos Principales',
      image: '🍝',
      popular: true
    },
    {
      id: 2,
      name: 'Ensalada César',
      description: 'Lechuga romana, crutones, parmesano y aderezo césar',
      price: 8.99,
      category: 'Ensaladas',
      image: '🥗',
      popular: false
    },
    {
      id: 3,
      name: 'Salmón a la Plancha',
      description: 'Salmón fresco con vegetales al vapor y salsa de eneldo',
      price: 18.99,
      category: 'Platos Principales',
      image: '🐟',
      popular: true
    },
    {
      id: 4,
      name: 'Risotto de Champiñones',
      description: 'Arroz arbóreo con champiñones silvestres y parmesano',
      price: 14.99,
      category: 'Platos Principales',
      image: '🍄',
      popular: false
    },
    {
      id: 5,
      name: 'Tiramisú',
      description: 'Postre italiano clásico con café y cacao',
      price: 6.99,
      category: 'Postres',
      image: '🍰',
      popular: true
    },
    {
      id: 6,
      name: 'Vino Tinto de la Casa',
      description: 'Selección especial de la bodega',
      price: 5.99,
      category: 'Bebidas',
      image: '🍷',
      popular: false
    }
  ];

  categories: string[] = ['Todos', 'Platos Principales', 'Ensaladas', 'Postres', 'Bebidas'];
  selectedCategory: string = 'Todos';
  searchTerm: string = '';

  constructor(private router: Router) { }

  get filteredItems(): MenuItem[] {
    return this.menuItems.filter(item => {
      const matchesCategory = this.selectedCategory === 'Todos' || item.category === this.selectedCategory;
      const matchesSearch = item.name.toLowerCase().includes(this.searchTerm.toLowerCase()) ||
        item.description.toLowerCase().includes(this.searchTerm.toLowerCase());
      return matchesCategory && matchesSearch;
    });
  }

  selectCategory(category: string) {
    this.selectedCategory = category;
  }

  goBack() {
    this.router.navigate(['/']);
  }
}
