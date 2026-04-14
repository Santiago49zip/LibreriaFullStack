import { Link } from "react-router-dom";

export default function Navbar() {
  return (
    <nav className="bg-gray-900 text-white p-4 flex gap-4">
      <Link to="/" className="hover:text-gray-300">Authors</Link>
      <Link to="/books" className="hover:text-gray-300">Books</Link>
      <Link to="/loans" className="hover:text-gray-300">Loans</Link>
      <Link to="/reports" className="hover:text-gray-300">Reports</Link>
    </nav>
  );
}