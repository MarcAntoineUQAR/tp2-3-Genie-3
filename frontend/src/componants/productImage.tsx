interface ProductImageProps {
  src: string | null;
  alt: string;
}

const DEFAULT_IMAGE = "/images/default.jpg";

function ProductImage({ src, alt }: ProductImageProps) {
  return (
    <img
      src={src || DEFAULT_IMAGE}
      alt={alt}
      onError={(e) => {
        e.currentTarget.onerror = null;
        e.currentTarget.src = DEFAULT_IMAGE;
      }}
    />
  );
}

export default ProductImage;