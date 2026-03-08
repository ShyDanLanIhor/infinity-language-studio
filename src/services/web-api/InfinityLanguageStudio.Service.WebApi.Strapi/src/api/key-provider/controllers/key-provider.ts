function SuccessOutcome(message: string | null = null) {
  return { status: 1, message };
}

function SuccessResult(value: any, message: string | null = null) {
  return { status: 1, value, message };
}

function FailureOutcome(message: string | null = null) {
  return { status: 2, message };
}

function FailureResult(value: any, message: string | null = null) {
  return { status: 2, value, message };
}

export default {
  async getGoogleMapsApiKey(ctx) {
    const apiKey = process.env.GoogleMapsApiKey;

    if (!apiKey) {
      ctx.response.status = 404;
      ctx.response.body = FailureOutcome('Could not find google api key');
      return;
    }

    ctx.response.status = 200;
    ctx.response.body = SuccessResult(apiKey);
  },
};
