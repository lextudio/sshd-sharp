/*
 * Licensed to the Apache Software Foundation (ASF) under one
 * or more contributor license agreements. See the NOTICE file
 * distributed with this work for additional information
 * regarding copyright ownership. The ASF licenses this file
 * to you under the Apache License, Version 2.0 (the
 * "License"); you may not use this file except in compliance
 * with the License. You may obtain a copy of the License at
 *
 * http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing,
 * software distributed under the License is distributed on an
 * "AS IS" BASIS, WITHOUT WARRANTIES OR CONDITIONS OF ANY
 * KIND, either express or implied. See the License for the
 * specific language governing permissions and limitations
 * under the License.
 */
namespace SshdSharp.Client.Channel.Exit;

using Sharpen;
using AbstractChannelRequestHandler = SshdSharp.Common.Channel.AbstractChannelRequestHandler;
using Buffer = SshdSharp.Common.Util.Buffer.Buffer;
using Channel = SshdSharp.Common.Channel.Channel;
using NamedResource = SshdSharp.Common.NamedResource;

/*
 * Provides a common base class for channel request handlers that deal with various &quot;<code>exit-XXX</code>&quot;
 * requests. Once such a request has been successfully processed, an {@link EventNotifier} can be invoked indicating the
 * processed event.
 *
 * @param  <V> Type of data being extracted from the request when processed
 * @author     <a href="mailto:dev@mina.apache.org">Apache MINA SSHD Project</a>
 */
public abstract class AbstractChannelExitRequestHandler<V> : AbstractChannelRequestHandler, NamedResource {
	protected internal readonly AtomicReference<V> holder;

	protected internal readonly global::SshdSharp.Common.Util.EventNotifier<string> notifier;

	/*
	 * @param holder   An {@link AtomicReference} that will hold the extracted request data
	 * @param notifier An {@link EventNotifier} to be invoked when request is successfully processed and the holder has
	 *                 been updated with the processed request data
	 */
	protected internal AbstractChannelExitRequestHandler(AtomicReference<V> holder, global::SshdSharp.Common.Util.EventNotifier<string> notifier) {
		this.holder = Objects.RequireNonNull<AtomicReference<V>>(holder, "No exit status holder");
		this.notifier = Objects.RequireNonNull<global::SshdSharp.Common.Util.EventNotifier<string>>(notifier, "No event notifier");
	}

	// see RFC4254 section 6.10
	public override global::SshdSharp.Common.Channel.RequestHandler.Result Process(Channel channel, string request, bool wantReply, Buffer buffer) {
		string name = GetName();
		if (name.Equals(request)) {
			V value = ProcessRequestValue(channel, request, buffer);
			if (value != null) {
				if (log.IsDebugEnabled()) {
					log.Debug("process({})[{}] wantReply={}: {}", channel, request, wantReply, value);
				}
				holder.Set(value);
				NotifyStateChanged(channel, request, value);
				return global::SshdSharp.Common.Channel.RequestHandler.Result.ReplySuccess;
			}
		}
		if (log.IsTraceEnabled()) {
			log.Trace("process({}) wantReply={} ignore request={}", channel, wantReply, request);
		}
		return global::SshdSharp.Common.Channel.RequestHandler.Result.Unsupported;
	}

	/*
	 * Invoked by default from {@link #process(Channel, String, boolean, Buffer)} when a request matching the handler's
	 * name is received
	 *
	 * @param  channel   The {@link Channel} through which the request was received
	 * @param  request   The received request - <B>Note:</B> guaranteed to match the handler's name if invoked from
	 *                   {@link #process(Channel, String, boolean, Buffer)}
	 * @param  buffer    The received {@link Buffer} for extracting the data
	 * @return           The extracted data - if {@code null} then request is ignored and {@code Unsupported} is
	 *                   returned
	 * @throws Exception If failed to process the received request buffer
	 */
	protected internal abstract V ProcessRequestValue(Channel channel, string request, Buffer buffer);

	/*
	 * Notifies that some change has been made to the data in the holder. The reported event is obtained via the
	 * {@link #getEvent(Channel, String, Object)} call
	 *
	 * @param channel The {@link Channel} through which the request was received
	 * @param request The processed request
	 * @param value   The processed value
	 */
	protected internal virtual void NotifyStateChanged(Channel channel, string request, V value) {
		string @event = GetEvent(channel, request, value);
		try {
			notifier.NotifyEvent(@event);
			if (log.IsDebugEnabled()) {
				log.Debug("notifyStateChanged({})[{}] event={}", channel, request, @event);
			}
		}
		catch (System.Exception e) when (!Sharpen.Throwables.IsError(e)) {
			Warn("notifyStateChanged({})[{}] Failed ({}) to notify event={}: {}", channel, request, e.GetType().GetSimpleName(), @event, e.Message, e);
			if (Sharpen.Throwables.IsRuntime(e)) {
				throw (System.Exception)e;
			}
			throw new System.ArgumentException(Throwables.TextOf(e), e);
		}
	}

	/*
	 * @param  channel The {@link Channel} through which the request was received
	 * @param  request The processed request
	 * @param  value   The processed value
	 * @return         The event name to be used - default: {@link #getName()} value
	 */
	protected internal virtual string GetEvent(Channel channel, string request, V value) {
		return GetName();
	}

	public abstract string GetName();
}
