// Service Worker 
const CACHE_NAME = 'samsung-store-v1';

self.addEventListener('install', function (event) {
    console.log('Service Worker instalado');
    self.skipWaiting();
});

self.addEventListener('activate', function (event) {
    console.log('Service Worker activado');
    event.waitUntil(self.clients.claim());
});

self.addEventListener('fetch', function (event) {
    
    event.respondWith(fetch(event.request));
});