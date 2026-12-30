---
title: Cross-Request LRU Caching
impact: HIGH
impactDescription: caches across requests
tags: server, cache, lru, cross-request
---

## Cross-Request LRU Caching

`React.cache()` only works within one request. A process-level LRU cache may be appropriate for public or safely shared data across sequential requests; it is not a generally safe replacement for request-scoped caching.

> **DevelopMel security adaptation:** This example is illustrative, not authorization-ready. Before any cross-request cache of user- or tenant-specific data, partition the key by every security-relevant identity and scope, authorize each request independently, and define invalidation for updates and permission/session revocation. Never let a cache hit bypass authorization. Do not cache sensitive/private data across requests unless isolation, freshness, concurrency, and invalidation guarantees have been explicitly designed and verified. Otherwise keep it request-scoped or do not cache it. The example below is intentionally not suitable for copying as production user-data caching.

**Implementation:**

```typescript
import { LRUCache } from 'lru-cache'

const cache = new LRUCache<string, any>({
  max: 1000,
  ttl: 5 * 60 * 1000  // 5 minutes
})

export async function getUser(id: string) {
  const cached = cache.get(id)
  if (cached) return cached

  const user = await db.user.findUnique({ where: { id } })
  cache.set(id, user)
  return user
}

// Request 1: DB query, result cached
// Request 2: cache hit, no DB query
```

Use when sequential user actions hit multiple endpoints needing the same data within seconds.

**With Vercel's [Fluid Compute](https://vercel.com/docs/fluid-compute):** LRU caching is especially effective because multiple concurrent requests can share the same function instance and cache. This means the cache persists across requests without needing external storage like Redis.

**In traditional serverless:** Each invocation runs in isolation, so consider Redis for cross-process caching.

Reference: [https://github.com/isaacs/node-lru-cache](https://github.com/isaacs/node-lru-cache)
