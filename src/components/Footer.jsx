import { PRICES, SERVICE_FEE, formatTL } from "../utils/pricing";

export default function Footer() {
  return (
    <footer className="site-footer">
      <div className="container">
        <p><strong>Kahve Sineması</strong> – Haftanın her günü seans var.</p>
        <p>
          Çarşamba halk günü {formatTL(PRICES.halk)} · Diğer günler öğrenci {formatTL(PRICES.ogrenci)}, tam {formatTL(PRICES.tam)} ·
          Hizmet bedeli {formatTL(SERVICE_FEE)}
        </p>
        <p>BMB315 Web Programlama ödevi – Hilal Orman (1240606050)</p>
      </div>
    </footer>
  );
}
