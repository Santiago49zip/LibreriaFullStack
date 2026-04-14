import { useEffect, useState } from "react";
import { api } from "../services/api";

export default function Reports() {
  const [data, setData] = useState(null);

  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");

  const fetchReports = async () => {
    try {
      setLoading(true);
      const res = await api.get("/Reports/summary");
      setData(res.data);
    } catch {
      setError("Error cargando reportes");
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    fetchReports();
  }, []);

  // LOADING
  if (loading) return <p className="text-gray-500">Loading...</p>;

  // ERROR
  if (error) return <p className="text-red-500">{error}</p>;

  if (!data) return <p className="text-gray-500">Sin datos</p>;

  return (
    <div className="max-w-4xl mx-auto space-y-6">
      <h1 className="text-2xl font-bold">Reportes</h1>

      {/* TOP AUTORES */}
      <div>
        <h2 className="text-xl font-semibold mb-2">
          Top 5 autores por páginas
        </h2>
        <table className="w-full border">
          <thead>
            <tr className="bg-gray-200">
              <th className="p-2 border">Autor</th>
              <th className="p-2 border">Total páginas</th>
            </tr>
          </thead>
          <tbody>
            {data.topAuthors.map((a, i) => (
              <tr key={i}>
                <td className="p-2 border">{a.authorName}</td>
                <td className="p-2 border">{a.totalPages}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>

      {/* AUTORES SIN LIBROS */}
      <div>
        <h2 className="text-xl font-semibold mb-2">
          Autores sin libros
        </h2>
        {data.authorsWithoutBooks.length === 0 ? (
          <p className="text-gray-500">Todos tienen libros</p>
        ) : (
          <ul className="list-disc pl-5">
            {data.authorsWithoutBooks.map((a, i) => (
              <li key={i}>{a.authorName}</li>
            ))}
          </ul>
        )}
      </div>

      {/* PROMEDIO */}
      <div>
        <h2 className="text-xl font-semibold mb-2">
          Promedio de páginas por libro
        </h2>
        <p className="text-lg">
          {data.averagePagesPerBook.toFixed(2)} páginas
        </p>
      </div>

      {/* LIBROS POR AUTOR */}
      <div>
        <h2 className="text-xl font-semibold mb-2">
          Libros por autor
        </h2>
        <table className="w-full border">
          <thead>
            <tr className="bg-gray-200">
              <th className="p-2 border">Autor</th>
              <th className="p-2 border">Total libros</th>
            </tr>
          </thead>
          <tbody>
            {data.booksPerAuthor.map((a, i) => (
              <tr key={i}>
                <td className="p-2 border">{a.authorName}</td>
                <td className="p-2 border">{a.totalBooks}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  );
}