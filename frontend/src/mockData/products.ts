import type { Product } from "../types/products";

export const productsMockData: Product[] = [
  {
    id: "1",
    name: "Clavier mécanique",
    description: "Clavier sans fil avec rétroéclairage et interrupteurs silencieux",
    price: 89.99,
    imageUrl: "/images/clavier.jpg",
  },
  {
    id: "2",
    name: "Souris ergonomique",
    description: "Souris verticale rechargeable pour réduire la fatigue du poignet",
    price: 49.99,
    imageUrl: "/images/souris.jpg",
  },
  {
    id: "3",
    name: "Écran 27 pouces",
    description: "Moniteur QHD avec dalle IPS et taux de rafraîchissement de 144 Hz",
    price: 349.99,
    imageUrl: "/images/ecran.jpg",
  },
  {
    id: "4",
    name: "Casque audio Bluetooth",
    description: "Casque à réduction de bruit active avec 30 heures d'autonomie",
    price: 129.5,
    imageUrl: "/images/casque.jpg",
  },
  {
    id: "5",
    name: "Webcam HD",
    description: "Webcam 1080p avec microphone intégré et couvercle de confidentialité",
    price: 59.0,
    imageUrl: "/images/webcam.jpg",
  },
  {
    id: "6",
    name: "Support pour ordinateur portable",
    description: "Support en aluminium réglable en hauteur et pliable",
    price: 34.99,
    imageUrl: "/images/support.jpg",
  },
  {
    id: "7",
    name: "Hub USB-C 7 en 1",
    description: "Hub avec HDMI, ports USB-A, lecteur de cartes SD et recharge 100 W",
    price: 44.95,
    imageUrl: "/images/hub.jpg",
  },
  {
    id: "8",
    name: "Tapis de bureau XL",
    description: "Grand tapis antidérapant en tissu pour clavier et souris",
    price: 24.99,
    imageUrl: "/images/tapis.jpg",
  },
];
