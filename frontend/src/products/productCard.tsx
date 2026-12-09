import { Link } from "react-router-dom";
import type { ProductCardProps } from "../types/products";
import ProductImage from "../componants/productImage";
import "../styles/products.css";

function ProductCard({ product, onAddToCart }: ProductCardProps) {
    const { id, name, description, price, image, isAvailable, category } = product;

    return (
        <article className="product-card">
            <Link className="product-card-link" to={`/product/${id}`}>
                <ProductImage src={image} alt={name} />
                <h3 className="product-card-name">{name}</h3>
            </Link>
            <p className="product-card-description">{description}</p>
            <p className="product-card-price">{price.toFixed(2)} $</p>
            <button
                className="add-to-cart-button"
                type="button"
                disabled={!isAvailable}
                onClick={() => onAddToCart(product, 1)}
            >
                Ajouter au panier
            </button>
        </article>
    );
}

export default ProductCard;