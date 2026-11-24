/*
 * Firmware ESP32 - Simulasi & Pembacaan Sensor Suhu (Bab 12)
 * Modul Praktikum: Membangun Aplikasi Desktop GUI & Komunikasi Serial dengan ESP32
 */

void setup() {
  // Inisialisasi komunikasi serial pada baud rate 9600 bps
  Serial.begin(9600);
  delay(1000);
}

void loop() {
  // Simulasi suhu (dalam rentang normal hingga potensi bahaya gudang)
  // Anda dapat mengganti ini dengan pembacaan sensor DHT11/DHT22/DS18B20 nyata
  float suhu = 36.2; 

  // Format pengiriman data serial: "Suhu: XX.X"
  Serial.print("Suhu: ");
  Serial.println(suhu);

  // Interval pengiriman tiap 2 detik (2000 ms)
  delay(2000);
}
