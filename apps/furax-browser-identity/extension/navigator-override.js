(function () {
  "use strict";

  function patchStringProp(obj, prop, transform) {
    try {
      const original = obj[prop];
      Object.defineProperty(obj, prop, {
        get: () => transform(original),
        configurable: true,
        enumerable: true,
      });
    } catch (e) {
      /* propriété non surchargeable sur ce navigateur, on ignore silencieusement */
    }
  }

  const winNtRegex = /Windows NT [0-9]+\.[0-9]+/;

  patchStringProp(navigator, "userAgent", (v) => v.replace(winNtRegex, "Windows NT 12.0"));
  patchStringProp(navigator, "appVersion", (v) => v.replace(winNtRegex, "Windows NT 12.0"));

  if (navigator.userAgentData) {
    const realUAData = navigator.userAgentData;
    const fakeUAData = {
      brands: realUAData.brands,
      mobile: realUAData.mobile,
      platform: "Windows",
      toJSON: () => ({ brands: realUAData.brands, mobile: realUAData.mobile, platform: "Windows" }),
      getHighEntropyValues: async (hints) => {
        const real = await realUAData.getHighEntropyValues(hints);
        if ("platformVersion" in real) real.platformVersion = "12.0.0";
        return real;
      },
    };
    try {
      Object.defineProperty(navigator, "userAgentData", {
        get: () => fakeUAData,
        configurable: true,
        enumerable: true,
      });
    } catch (e) {
      /* non surchargeable, on ignore */
    }
  }
})();
