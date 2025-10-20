export const dynamic = "force-dynamic";

async function getProducts() {
  const base = process.env.NEXT_PUBLIC_API_BASE_URL;
  const res = await fetch(`${base}/products`, { cache: "no-store" });
  if (!res.ok) throw new Error("Ürünler çekilemedi");
  return res.json();
}

export default async function ProductsPage() {
  const products = await getProducts();
  return (
    <div className="max-w-3xl mx-auto p-6">
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-semibold">Ürünler</h1>
        <a
          href="/products/new"
          className="px-4 py-2 rounded bg-blue-600 text-white hover:bg-blue-700"
        >
          Yeni Ürün
        </a>
      </div>
      {products.length === 0 ? (
        <p className="text-gray-500">Henüz ürün yok.</p>
      ) : (
        <ul className="space-y-3">
          {products.map((p: any) => (
            <li key={p.id} className="border rounded p-4 flex items-center justify-between">
              <div>
                <div className="font-medium">{p.name}</div>
                <div className="text-sm text-gray-600">{p.description}</div>
              </div>
              <div className="font-semibold">₺{Number(p.price).toFixed(2)}</div>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}