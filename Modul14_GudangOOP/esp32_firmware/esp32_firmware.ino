/*
 * Firmware ESP32 - Monitoring Suhu & Kendali Aktuator Fan/Alarm (Bab 14)
 * Komunikasi Serial Bi-Directional (Dua Arah) antara ESP32 & Aplikasi Desktop C#
 */

const int fanPin = 5;    // Pin PWM / Relay Kipas (Fan)
const int alarmPin = 18; // Pin Buzzer / LED Alarm

unsigned long lastSendTime = 0;
const unsigned long sendInterval = 2000; // Kirim data suhu setiap 2 detik

void setup() {
  Serial.begin(9600);
  pinMode(fanPin, OUTPUT);
  pinMode(alarmPin, OUTPUT);
  digitalWrite(fanPin, LOW);
  noTone(alarmPin);
  delay(1000);
}

void loop() {
  // 1. Baca perintah masuk dari Aplikasi Desktop PC (Bab 14 Langkah 4)
  if (Serial.available()) {
    String cmd = Serial.readStringUntil('\n');
    cmd.trim(); // Hapus spasi / karakter \r yang tersisa

    if (cmd == "FAN_ON") {
      digitalWrite(fanPin, HIGH);
      noTone(alarmPin);
    }
    else if (cmd == "FAN_OFF") {
      digitalWrite(fanPin, LOW);
      noTone(alarmPin);
    }
    else if (cmd == "ALARM") {
      tone(alarmPin, 1000);
      digitalWrite(fanPin, HIGH);
    }
    else if (cmd.startsWith("PWM:")) {
      int val = cmd.substring(4).toInt();
      val = constrain(val, 0, 255);
      analogWrite(fanPin, val);
    }
  }

  // 2. Kirim data pembacaan sensor suhu ke PC setiap 2 detik (non-blocking)
  if (millis() - lastSendTime >= sendInterval) {
    lastSendTime = millis();

    // Simulasi suhu (ganti dengan pembacaan sensor DHT11/DHT22/DS18B20 nyata)
    float suhu = 36.2;

    Serial.print("Suhu: ");
    Serial.println(suhu);
  }
}
