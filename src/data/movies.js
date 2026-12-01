// Geçici (mock) film verisi. Arka uç eklenince REST API'den gelecek.
export const initialMovies = [
  { id: 1, title: "Gece Yarısı Treni", genre: "Gerilim", duration: 118, rating: "13+", color: "#8c5a2b",
    synopsis: "Son sefere binen bir grup yolcu, vagonlardan birinde saklanan sırrı çözmek zorunda kalır." },
  { id: 2, title: "Kahve Kokulu Sokaklar", genre: "Romantik Komedi", duration: 104, rating: "Genel", color: "#b08a5f",
    synopsis: "İstanbul'un arka sokaklarında açılan küçük bir kafe, iki yabancının hayatını değiştirir." },
  { id: 3, title: "Toprağın Çocukları", genre: "Dram", duration: 132, rating: "7+", color: "#7a5a3a",
    synopsis: "Anadolu'da üç kuşaktan bir ailenin, bağ bozumu mevsiminde yüzleşmesi." },
  { id: 4, title: "Yıldız Tozu Yolculuğu", genre: "Bilim Kurgu", duration: 141, rating: "13+", color: "#9c7a52",
    synopsis: "Küçük bir mürettebat, kaybolan bir kolonin izini sürmek için galaksinin kıyısına gider." },
  { id: 5, title: "Minik Kaşifler", genre: "Animasyon", duration: 92, rating: "Genel", color: "#c49a6c",
    synopsis: "Bahçedeki karıncalar, evin duvarlarının ardındaki gizli dünyayı keşfe çıkar." },
  { id: 6, title: "Son Perde", genre: "Dram", duration: 110, rating: "15+", color: "#6b4a2c",
    synopsis: "Kapanmak üzere olan eski bir tiyatroda, oyuncular son gösteri için bir araya gelir." },
];

export const genres = ["Dram", "Gerilim", "Romantik Komedi", "Bilim Kurgu", "Animasyon", "Komedi", "Aksiyon", "Belgesel"];
export const ratings = ["Genel", "7+", "13+", "15+", "18+"];
