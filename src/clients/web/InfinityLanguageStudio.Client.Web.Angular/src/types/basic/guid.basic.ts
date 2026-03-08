export class Guid {
    private str: string;

    private constructor(str?: string) {
        this.str = str || Guid.create();
    }

    public toString() {
        return this.str;
    }

    public toJSON(): string {
        return this.toString();
    }

    public static create() {
        let time = new Date().getTime();

        if (
            window.performance &&
            typeof window.performance.now === 'function'
        ) {
            time += performance.now();
        }

        return 'xxxxxxxx-xxxx-4xxx-yxxx-xxxxxxxxxxxx'.replace(
            /[xy]/g,
            (character) => {
                let replacement = ((time + Math.random() * 16) % 16) | 0;
                time = Math.floor(time / 16);
                return (
                    character == 'x' ? replacement : (replacement & 0x3) | 0x8
                ).toString(16);
            },
        );
    }

    public static isValid(guid: string): boolean {
        const guidPattern =
            /^[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-4[0-9a-fA-F]{3}-[89a-fA-F]{1}[0-9a-fA-F]{3}-[0-9a-fA-F]{12}$/;
        return guidPattern.test(guid);
    }

    public static parse(guid: string): Guid {
        if (!Guid.isValid(guid)) {
            throw new Error('Invalid GUID format');
        }
        return new Guid(guid);
    }
}
