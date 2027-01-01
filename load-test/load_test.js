import http from 'k6/http';
import { check, sleep } from 'k6';
import { htmlReport } from 'https://raw.githubusercontent.com/benc-uk/k6-reporter/main/dist/bundle.js';

export const options = {
  stages: [
    { duration: '15s', target: 20 }, // Ramp-up: 0 -> 20 korisnika za 15s
    { duration: '30s', target: 50 }, // Stabilno opterećenje: 50 korisnika
    { duration: '15s', target: 0 },  // Ramp-down: 50 -> 0 korisnika za 15s
  ],
  thresholds: {
    http_req_duration: ['p(95)<1500'],
    http_req_failed: ['rate<0.05'],
  },
};

const BASE_URL = 'https://api.practicesoftwaretesting.com';

export default function () {
  const res = http.get(`${BASE_URL}/products`, {
    headers: { Accept: 'application/json' },
  });

  const ok = check(res, {
    'status je 200': (r) => r.status === 200,
    'vrijeme odziva < 1500ms': (r) => r.timings.duration < 1500,
  });

  if (!ok) {
    console.log(`Fail -> status: ${res.status}, error: ${res.error}`);
  }

  sleep(1);
}

export function handleSummary(data) {
  return {
    'load-test/report.html': htmlReport(data),
    'load-test/summary.json': JSON.stringify(data, null, 2),
  };
}