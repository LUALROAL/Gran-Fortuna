import { CommonModule } from '@angular/common';
import { Component } from '@angular/core';
import { Router } from '@angular/router';

interface KidsMenu {
  id: number;
  name: string;
  description: string;
  price: number;
  image: string;
  category: string;
  funFact: string;
}


@Component({
  selector: 'app-kids-zone',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './kids-zone.component.html',
  styleUrl: './kids-zone.component.css'
})
export class KidsZoneComponent {
 menus: KidsMenu[] = [
    {
      id: 1,
      name: '🍔 Hamburguesa Feliz',
      description: 'Hamburguesa con queso, papas fritas y juguete sorpresa',
      price: 8.99,
      image: '🍔',
      category: 'Comida',
      funFact: '¡Nuestras hamburguesas son tan divertidas que hasta se sonríen!'
    },
    {
      id: 2,
      name: '🍕 Pizza de Dinosaurio',
      description: 'Pizza con forma de dinosaurio y muchos colores',
      price: 10.99,
      image: '🍕',
      category: 'Comida',
      funFact: 'Los dinosaurios adoraban nuestra pizza... ¡por eso se extinguieron!'
    },
    {
      id: 3,
      name: '🎨 Nuggets Arcoíris',
      description: 'Nuggets de pollo de colores con salsas divertidas',
      price: 7.99,
      image: '🍗',
      category: 'Comida',
      funFact: 'Cada color tiene un sabor secreto diferente'
    },
    {
      id: 4,
      name: '🧁 Cupcake Mágico',
      description: 'Cupcake que cambia de color mientras lo comes',
      price: 4.99,
      image: '🧁',
      category: 'Postre',
      funFact: '¡Este cupcake tiene poderes mágicos! (pero no te hará invisible)'
    },
    {
      id: 5,
      name: '🍹 Bebida Espacial',
      description: 'Bebida gasificada que brilla en la oscuridad',
      price: 3.99,
      image: '🥤',
      category: 'Bebida',
      funFact: 'Los astronautas toman esto en el espacio'
    }
  ];



    selectedMenu: KidsMenu | null = null;
  showAnimation: boolean = false;

  constructor(private router: Router) {}

  ngOnInit() {
    this.startRandomAnimations();
  }

  selectMenu(menu: KidsMenu) {
    this.selectedMenu = menu;
    this.showAnimation = true;
    setTimeout(() => this.showAnimation = false, 2000);
  }

  startRandomAnimations() {
    setInterval(() => {
      if (!this.showAnimation && Math.random() > 0.7) {
        this.showAnimation = true;
        setTimeout(() => this.showAnimation = false, 1500);
      }
    }, 5000);
  }

  playSound() {
    // Simular sonido divertido
    console.log('¡Sonido divertido!');
  }

  goBack() {
    this.router.navigate(['/']);
  }
}
